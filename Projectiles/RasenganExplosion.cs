using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NarutoItems.Projectiles
{
    /// <summary>
    /// 螺旋丸的爆炸。既承担伤害结算，也播放自定义爆炸序列帧。
    /// 由 lsg.OnKill 生成：
    ///   ai[0] = 封顶后的充能值（用来算百分比伤害）
    ///   ai[1] = 释放时的 scale（用来算爆炸半径）
    ///   ai[2] = 纯伤害（与百分比取最大值）
    /// </summary>
    public class RasenganExplosion : ModProjectile
    {
        /// <summary>必须与 lsg 的 MaxCharge 完全一致：充能封顶值。
        /// 只改一边会让满蓄力时的百分比缩水（例如只改 lsg 会变成 1000/1200 = 83%）。</summary>
        private const float MaxCharge = 1000f;

        /// <summary>贴图不透明区域 / 帧宽 = 54 / 60，与 lsg 保持一致。</summary>
        private const float VisualDiameterRatio = 54f / 60f;

        // ===================== 爆炸动画参数 =====================
        /// <summary>序列帧总数。必须与 RasenganExplosion.png 的纵向帧数一致。</summary>
        private const int ExplosionFrames = 6;

        /// <summary>每帧持续多少游戏帧。4/3 ≈ 1.33 —— 比原本的 4 快 3 倍。</summary>
        private const float FrameTicks = 4f / 3f;

        /// <summary>整个爆炸的存活时长（游戏帧）。6 × 4/3 = 8 帧 ≈ 0.13 秒，闪一下即散。</summary>
        private const int ExplosionLifetime = (int)(ExplosionFrames * FrameTicks);

        /// <summary>只在前几帧结算伤害；之后转纯视觉，避免后续走进范围的敌人也挨打。</summary>
        private const int DamageTicks = 3;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = ExplosionFrames;

            // 不需要参与小地图/图鉴等统计
            ProjectileID.Sets.DontAttachHideToAlpha[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = ExplosionLifetime;
            Projectile.DamageType = DamageClass.Magic;
            // 注意：这里【不能】设 Projectile.hide = true，否则贴图不会被绘制

            // ★ 每个敌人只结算一次，从根上杜绝多判
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;

                // 视觉直径 = 60 × scale × (54/60) = 54 × scale
                // 决策：爆炸【半径】取该视觉直径
                float visualDiameter = 60f * Projectile.ai[1] * VisualDiameterRatio;
                int size = (int)(visualDiameter * 2f);   // 半径 → 直径
                if (size < 2) size = 2;

                Vector2 center = Projectile.Center;
                Projectile.width = size;
                Projectile.height = size;
                Projectile.Center = center;
            }

            // ★ 只在开头 DamageTicks 帧结算伤害 —— 存活时间拉长到 24 帧后，
            //   如果还每帧判定，0.4 秒内走进范围的敌人也会被算进去。
            if (ExplosionLifetime - Projectile.timeLeft < DamageTicks)
                Projectile.Damage();
            else
                Projectile.friendly = false;
        }

        /// <summary>该目标这一击的【百分比伤害】值。</summary>
        private float GetPercentDamage(NPC target)
        {
            float ratio  = Projectile.ai[0] / MaxCharge;    // 充能比例 0 ~ 1
            float maxPct = target.boss ? 0.20f : 1.00f;     // Boss 20%，普通敌人 100%
            return target.lifeMax * ratio * maxPct;
        }

        /// <summary>这一击是否由【百分比】胜出（否则就是纯伤害胜出）。</summary>
        private bool IsPercentWin(NPC target)
        {
            return GetPercentDamage(target) > Projectile.ai[2];
        }

        /// <summary>
        /// 按每个目标自己的最大生命计算百分比伤害，并与纯伤害取最大值。
        /// </summary>
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            float percentDamage = GetPercentDamage(target);
            float flatDamage    = Projectile.ai[2];

            // ★ 百分比伤害 与 纯伤害 取最大值
            modifiers.SourceDamage.Base = Math.Max(percentDamage, flatDamage);

            // ★ 覆盖击退方向：把敌人往【远离爆心】的方向推。
            // 不覆盖的话，弹幕 velocity 恒为 0 → Projectile.direction 保持 1(右)，
            // 所有敌人都被统一推向右边。
            modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;

            // ★ 只有【百分比胜出】时才隐藏引擎数字、改用银色；
            //   纯伤害胜出时保持引擎默认（普通颜色），避免低血量敌人也弹银字。
            if (IsPercentWin(target))
                modifiers.HideCombatText();
        }

        /// <summary>
        /// 决定这一击能命中哪些目标：
        ///   · 友好 NPC（村民）一律不打 —— 螺旋丸不该误杀村民
        ///   · 墙后打不到 —— 与爆心之间没有实心物块阻挡才结算
        /// </summary>
        public override bool? CanHitNPC(NPC target)
        {
            if (target.friendly) return false;
            return Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1);
        }

        /// <summary>只有【百分比胜出】时才补一个银色战斗文本。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (IsPercentWin(target))
                CombatText.NewText(target.getRect(), Color.Silver, damageDone, true);
        }

        /// <summary>播放爆炸序列帧。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            int elapsed    = ExplosionLifetime - Projectile.timeLeft;
            int frameIndex = Math.Clamp((int)(elapsed / FrameTicks), 0, ExplosionFrames - 1);

            Texture2D tex    = TextureAssets.Projectile[Projectile.type].Value;
            int       frameH = tex.Height / ExplosionFrames;
            Rectangle src    = new Rectangle(0, frameH * frameIndex, tex.Width, frameH);

            // 让贴图直径 = 爆炸判定直径，再随时间轻微扩张增强冲击感
            float scale = Projectile.width / (float)tex.Width;
            scale *= MathHelper.Lerp(0.92f, 1.06f, elapsed / (float)ExplosionLifetime);

            Main.EntitySpriteDraw(
                tex,
                Projectile.Center - Main.screenPosition,
                src,
                lightColor,
                Projectile.rotation,
                new Vector2(src.Width / 2f, src.Height / 2f),
                scale,
                SpriteEffects.None,
                0);

            return false;   // 阻止默认绘制
        }
    }
}
