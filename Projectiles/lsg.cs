using NarutoItems.Content.Items;
using NarutoItems.Systems;
using Humanizer.Bytes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace NarutoItems.Projectiles
{
    public class lsg : ModProjectile
    {
        // ===================== 平衡常量 =====================
        /// <summary>
        /// 充能封顶值。同时也是「球体长到最大」的阈值 —— 两者必须相同，
        /// 否则会出现「尺寸已满、却还要空憋一段时间」的死区。
        /// 纯伤害上限 = MaxCharge / 60 ≈ 16.7×（由 20× 下调）。
        /// 百分比上限【不变】：爆炸侧 ratio = ai[0] / MaxCharge 满蓄力时仍为 1。
        /// </summary>
        private const float MaxCharge = 1000f;

        /// <summary>
        /// 蓄力耗时倍率。Time 每帧只涨 1/该值，实际蓄满时间 = MaxCharge × 该值（帧）。
        /// 只影响蓄力快慢，【不影响】封顶伤害与爆炸百分比比例。
        ///   1   → 1000 帧 ≈ 16.7 秒
        ///   3   → 3000 帧 = 50 秒
        ///   1.5 → 1500 帧 = 25 秒（当前，速率 2/3 每帧）
        /// </summary>
        private const float ChargeTimeMultiplier = 1.5f;

        /// <summary>满蓄力后再等多少帧自动原地爆炸（60fps → 300 帧 = 5 秒）。</summary>
        private const float FullChargeHoldFrames = 300f;

        /// <summary>低于此帧数松手则直接消失、不爆炸。</summary>
        private const int MinChargeFrames = 30;

        private const float ThrowSpeed = 45f;
        private const float MinScale = 0.5f;
        private const float MaxScale = 5.0f;

        /// <summary>贴图不透明区域 / 帧宽 = 54 / 60，用来算「视觉直径」。</summary>
        private const float VisualDiameterRatio = 54f / 60f;

        /// <summary>飞行距离 = 视觉直径 × 该倍数。</summary>
        private const float FlyDistanceMul = 3f;

        // ===================== 手持手感常量 =====================
        /// <summary>球体近边与玩家中心之间的固定间隙。</summary>
        private const float HoldGap = 8f;

        /// <summary>球心距玩家中心的上限（超过就锁在这个值）。</summary>
        private const float MaxHoldDistance = 100f;

        /// <summary>手持微动 5-2：手腕摆动幅度（垂直方向）。</summary>
        private const float ArmSwingAmplitude = 3f;

        /// <summary>手持微动 5-3：呼吸浮动幅度（沿瞄准方向）。</summary>
        private const float BreathAmplitude = 2f;

        /// <summary>手持跟随平滑度（越小越"甩"，1 = 瞬移）。</summary>
        private const float HoldLerp = 0.5f;

        /// <summary>物块碰撞框尺寸（只影响撞墙引爆，不影响伤害判定框）。</summary>
        private const int TileCollideBoxSize = 20;

        // ===================== 状态访问器 =====================
        // ai[0] = 充能帧计数(Time)   ai[1] = 是否已释放   ai[2] = 封顶后的充能值(Charged)
        // localAI[0] = 已飞行距离     localAI[1] = 满蓄力倒计时是否已启动

        private float Time
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        private bool HasBeenReleased
        {
            get => Projectile.ai[1] == 1f;
            set => Projectile.ai[1] = value ? 1f : 0f;
        }

        /// <summary>封顶后的有效充能值。释放后不再变化，供伤害与爆炸弹幕使用。</summary>
        private float Charged
        {
            get => Projectile.ai[2];
            set => Projectile.ai[2] = value;
        }

        private float FlownDistance
        {
            get => Projectile.localAI[0];
            set => Projectile.localAI[0] = value;
        }

        private bool FullChargeTimerStarted
        {
            get => Projectile.localAI[1] == 1f;
            set => Projectile.localAI[1] = value ? 1f : 0f;
        }

        /// <summary>
        /// 弹幕生成时的【基础伤害】。只记一次，存在 localAI[2]。
        /// Release 会改写 Projectile.damage，所以必须单独留一份，否则重复相乘。
        /// </summary>
        private float BaseDamage
        {
            get => Projectile.localAI[2];
            set => Projectile.localAI[2] = value;
        }

        /// <summary>按当前充能算出的「纯伤害」= 基础伤害 × Charged / 60。</summary>
        private int DirectDamage => (int)(BaseDamage * Charged / 60f);

        /// <summary>已成功释放（供 OnKill 判断是否应该生成爆炸）。</summary>
        public bool r = false;

        private int frame = 0;
        private int frameCounter = 0;
        private const int FrameSpeed = 5;
        private const int TotalFrames = 3;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = TotalFrames;
        }

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.light = 3.0f;
            Projectile.timeLeft = 1200;
            DrawOriginOffsetX = -Projectile.width / 2;
            DrawOriginOffsetY = -Projectile.height / 2;
            Projectile.DamageType = DamageClass.Magic;

            // 免疫策略是【分阶段】的（见 Charge / Release）：
            //   蓄力期：不做本地免疫限制 → 贴着敌人会持续反复伤害
            //   释放后：penetrate = 1 → 撞到第一个敌人就引爆
            // 这里不再全局设置 usesLocalNPCImmunity，否则手持期也只能打一次。
        }

        public override void AI()
        {
            AnimateProjectile();
            Player owner = Main.player[Projectile.owner];

            // ★ 蓄力耗时：每帧只涨 1/ChargeTimeMultiplier，蓄满时间随之 ×该值
            Time += 1f / ChargeTimeMultiplier;

            // 第一帧记下基础伤害（Release 之后 Projectile.damage 会被改写）
            if (BaseDamage == 0f && Projectile.damage > 0)
                BaseDamage = Projectile.damage;

            if (!HasBeenReleased)
                Charge(owner);
            else
                Fly();
        }

        // ===================== 阶段一：手持蓄力 =====================
        private void Charge(Player owner)
        {
            // 蓄力期：不限制穿透与免疫 → 贴在敌人身上可以反复造成伤害
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = false;

            float attackSpeed = owner.GetAttackSpeed(DamageClass.Generic);

            // ★ 充能封顶：越蓄越高，到 MaxCharge 就停住
            float charged = Math.Min(Time * attackSpeed, MaxCharge);
            Charged = charged;

            // 尺寸：与充能上限同步到顶。用 MaxCharge 而非硬编码 1000，
            // 保证「长满」和「蓄满」永远在同一刻发生，死区不会再次出现
            float progress = MathHelper.Clamp(charged / MaxCharge, 0f, 1f);
            Projectile.scale = MathHelper.Lerp(MinScale, MaxScale, progress);

            // 判定框跟随视觉尺寸（原为 baseSize=30，只有视觉的一半，这里改成 60 对齐）
            int newSize = (int)(60f * Projectile.scale);
            if (newSize < 1) newSize = 1;
            Vector2 oldCenter = Projectile.Center;
            Projectile.width = newSize;
            Projectile.height = newSize;
            Projectile.Center = oldCenter;

            // ★ 生命期控制 —— 这是「封顶后不爆炸」的关键
            if (charged >= MaxCharge)
            {
                if (!FullChargeTimerStarted)
                {
                    FullChargeTimerStarted = true;
                    Projectile.timeLeft = (int)FullChargeHoldFrames;   // 启动 5 秒倒计时
                }
                // 之后不再重置 timeLeft → 5 秒到就会自然死亡 → OnKill 原地爆炸
            }
            else
            {
                Projectile.timeLeft = 2;   // 蓄力期永不自然死亡
            }

            // ── 手持位置 ──
            Vector2 dir = (Main.MouseWorld - owner.Center).SafeNormalize(Vector2.UnitX);

            // 球体视觉半径 = 30 × scale；近边与玩家保持固定间隙，但球心距离封顶 100px
            float orbRadius = 30f * Projectile.scale;
            float holdDistance = Math.Min(orbRadius + HoldGap, MaxHoldDistance);

            owner.heldProj = Projectile.whoAmI;
            owner.itemTime = 2;
            owner.itemAnimation = 2;

            // 5-1：朝向改成按鼠标判定（原来是按 velocity.X，站着不动永远朝右）
            owner.direction = Main.MouseWorld.X >= owner.Center.X ? 1 : -1;

            // 5-2 / 5-3：手持微动 —— 手腕摆动（垂直）+ 呼吸浮动（沿朝向）
            Vector2 perp = new Vector2(-dir.Y, dir.X);
            float t = Main.GlobalTimeWrappedHourly;
            float armSwing = (float)Math.Sin(t * 4f) * ArmSwingAmplitude;
            float breath   = (float)Math.Sin(t * 2f) * BreathAmplitude;

            Vector2 targetPos = owner.Center + dir * (holdDistance + breath) + perp * armSwing;

            // 5-4：跟随平滑
            Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, HoldLerp);
            Projectile.velocity = Vector2.Zero;

            // 松手 / 失去控制 → 丢出
            if (!owner.channel || owner.CCed || owner.noItems)
            {
                Release(owner);

                if (r)   // 成功释放才会进入飞行阶段
                {
                    FlownDistance = 0f;
                    Projectile.timeLeft = 600;   // 兜底，防止永久存在
                }
            }
        }

        // ===================== 阶段二：定距飞行 =====================
        private void Fly()
        {
            FlownDistance += Projectile.velocity.Length();

            // ★ 方案 A′：飞行期 friendly = false（零伤害），引擎因此不做 NPC 碰撞检测，
            //   所以这里用引擎自己的 Colliding() 手动补上「碰到敌人就引爆」。
            //   过滤规则：只跳过【友好 NPC(村民)】；
            //   不朽 / 不受伤 / 小动物 等一切非友好目标都会引爆。
            Rectangle myHitbox = Projectile.Hitbox;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.active || npc.friendly) continue;

                if (Projectile.Colliding(myHitbox, npc.Hitbox))
                {
                    Projectile.Kill();   // 碰到敌人 → 原地引爆
                    return;
                }
            }

            // 视觉直径 = 60 × scale × (54/60) = 54 × scale
            float visualDiameter = 60f * Projectile.scale * VisualDiameterRatio;
            float flyDistance = visualDiameter * FlyDistanceMul;

            if (FlownDistance >= flyDistance)
                Projectile.Kill();   // 飞满距离 → 引爆
        }

        private void Release(Player owner)
        {
            if (Time < MinChargeFrames)
            {
                Projectile.Kill();   // 充能不足，直接消失（OnKill 里会拦掉爆炸）
                return;
            }

            // ★ 伤害累积：与体积同步封顶，上限 20×
            // 用记下来的 BaseDamage 计算，避免在 Projectile.damage 上重复相乘
            Projectile.damage = DirectDamage;

            Vector2 dir = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX);
            Projectile.velocity = dir * ThrowSpeed;

            // ★ 方案 A：飞行期不造成任何伤害 —— 伤害全部由爆炸结算。
            //   否则飞行撞击(lsg)和爆炸(RasenganExplosion)是两个独立弹幕、
            //   免疫计时器各自独立，Boss 会被算两次。
            Projectile.friendly = false;

            Projectile.tileCollide = true;   // ★ 撞到物块就引爆（物块碰撞与 friendly 无关）

            HasBeenReleased = true;
            r = true;
            Projectile.netUpdate = true;
        }

        // ===================== 物块碰撞 =====================
        /// <summary>
        /// 只把「物块碰撞框」缩到 20×20 —— 伤害判定框仍是 Projectile.width/height（最大 300）。
        /// 否则巨大的球体一脱手就会擦到脚下的地面，原地自爆。
        /// </summary>
        public override bool TileCollideStyle(ref int width, ref int height,
                                              ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width = TileCollideBoxSize;
            height = TileCollideBoxSize;
            hitboxCenterFrac = new Vector2(0.5f, 0.5f);   // 以球心为中心
            return true;
        }

        /// <summary>返回 true = 走原生物块碰撞流程（原生的处理就是 Kill 掉弹幕）→ OnKill 生成爆炸。</summary>
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            return true;
        }

        // ===================== 命中 =====================
        /// <summary>
        /// 覆盖击退方向：把敌人往【远离球心】的方向推。
        /// 蓄力期 Projectile.velocity 恒为 Vector2.Zero，Terraria 推不出方向，
        /// Projectile.direction 会一直保持默认值 1(右)，导致所有敌人被统一推向右边。
        /// </summary>
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;

            // ★ 手持蓄力期：伤害降到 1/10
            if (!HasBeenReleased)
                modifiers.FinalDamage *= 0.1f;
        }

        // ===================== 爆炸 =====================
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item62);

            // 爆炸粒子：参数按尺寸缩放但【必须封顶】
            // 原写法 Scale = width/9、速度 = width/5 —— 满蓄力时速度达 60px/帧，
            // 粒子一帧就飞出屏幕，看起来像"没有粒子效果"。
            float k = Projectile.width / 60f;                          // 1 → 5
            float dustScale = MathHelper.Clamp(1.5f * k, 1.2f, 5f);
            float dustSpeed = MathHelper.Clamp(5f * k, 4f, 11f);
            int dustCount = 36 + (int)(k * 12);                        // 36 → 96

            for (int i1 = 1; i1 <= dustCount; i1++)
            {
                Dust d2 = Dust.NewDustDirect
                (
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.BlueFlare,
                    SpeedX: Main.rand.NextFloat(-3f, 3f),
                    SpeedY: Main.rand.NextFloat(-3f, 3f),
                    Alpha: 150,
                    Scale: dustScale
                );
                d2.noGravity = true;
                d2.velocity = new Vector2(dustSpeed, 0).RotatedBy(i1 * MathHelper.TwoPi / dustCount);
            }

            // 充能不足又没丢出 → 只是消失，不炸
            bool wasFullCharge = Charged >= MaxCharge;
            if (!r && !wasFullCharge)
            {
                base.OnKill(timeLeft);
                return;
            }

            // ★ 生成独立的爆炸判定体，伤害全部交给它
            //   （不再自己遍历 Main.npc 直接改 life —— 那样会绕过伤害管线并造成多判）
            Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                Projectile.Center,
                Vector2.Zero,
                ModContent.ProjectileType<RasenganExplosion>(),
                1, 0, Projectile.owner,
                Charged,             // ai[0] → 算百分比
                Projectile.scale,    // ai[1] → 算爆炸半径
                DirectDamage);       // ai[2] → 纯伤害（与百分比取最大值）

            base.OnKill(timeLeft);
        }

        private void AnimateProjectile()
        {
            frameCounter++;

            if (frameCounter >= FrameSpeed)
            {
                frameCounter = 0;
                frame = (frame + 1) % TotalFrames;
            }

            Projectile.frame = frame;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

            int frameHeight = texture.Height / Main.projFrames[Projectile.type];

            Rectangle sourceRect = new Rectangle(0, frameHeight * Projectile.frame, texture.Width, frameHeight);

            Vector2 origin = new Vector2(sourceRect.Width / 2f, sourceRect.Height / 2f);

            Vector2 drawPos = Projectile.Center - Main.screenPosition;

            Main.EntitySpriteDraw(
                texture,
                drawPos,
                sourceRect,
                lightColor,
                Projectile.rotation,
                origin,
                Projectile.scale,
                SpriteEffects.None,
                0
            );

            return false;
        }
    }
}
