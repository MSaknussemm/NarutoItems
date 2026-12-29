using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Terraria.Audio;
using NarutoItems.Content.Items;
using NarutoItems.Buffs;
using System.Numerics;
using System.Xml;
using System.Data;
using Microsoft.Xna.Framework;
using Mono.Cecil;

using Terraria.DataStructures;

using NarutoItems.Projectiles;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics.Shaders;
namespace NarutoItems
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class Player1 : ModPlayer
    {
        public bool hass = false;
        public int xr = 0;
        public bool haseyeshadow = false;
        public bool v = false;
        public Color eyeshadowcolor = Color.Black;
        /// <summary>眼影要套用的染料着色器 ID。0 = 该配饰槽没有染料，回退到按槽位取色。</summary>
        public int eyeshadowShader = 0;
        public override void PostUpdateEquips()
        {
            // ★ 仙人模式属性乘区 —— 必须在这里做，不能放 PostUpdate。
            //   IL_026bb 早于本帧所有会读这些属性的地方：
            //     跑动/跳跃 HorizontalMovement(IL_0464f) / JumpMovement(IL_0486f)
            //     接触伤害 Update_NPCCollision(IL_06b12)
            //     武器使用与伤害 ItemCheckWrapped(IL_0857f)
            //   放在 PostUpdate(IL_0860f) 里则全部无效（只有螺旋丸蓄力能吃到，
            //   因为弹幕 AI 在同一 tick 内晚于 Player.Update）。
            if (xr > 7200 && xr <= 9720)
            {
                Player.GetDamage(DamageClass.Generic) *= 1.5f;
                Player.GetAttackSpeed(DamageClass.Generic) *= 1.5f;
                Player.moveSpeed *= 1.5f;
                Player.statDefense *= 1.5f;
                // ⚠ 故意不写 runAcceleration：引擎在 IL_03190 会做
                //   runAcceleration *= moveSpeed，moveSpeed 已经 ×1.5，
                //   再手动乘一次会变成 2.25×。
            }

            
            if(hass != true)
            {
                if(xr > 0)
                {
                    Player.stoned = true;
                }
           
            }

            else if (hass == true)
            {
                if (NarutoItems.key5.JustPressed && xr == 0)
                {

                  
                    for (int i = 0; i < Player.buffType.Length; i++)
                    {
                        if (Player.buffTime[i] > 0 && Main.debuff[Player.buffType[i]] && Player.buffType[i] != ModContent.BuffType<S2>() && Player.buffType[i] != BuffID.PotionSickness)
                        {
                            Player.buffTime[i] = 0;
                        }
                    }
                    xr = 9780;
                    Player.AddBuff(ModContent.BuffType<S1>(), 2580);
                    Player.immune = true;
                    Player.immuneTime = 15;
                    SoundEngine.PlaySound(SoundID.Item74);
                    for (int j = 0; j <= 25; j++)
                    {
                        Dust d2 = Dust.NewDustDirect
                     (
                         Player.position,
                         Player.width,
                         Player.height,
                         DustID.BlueFlare,
                         SpeedX: Main.rand.NextFloat(-3f, 3f),
                         SpeedY: Main.rand.NextFloat(-3f, 3f),
                         Alpha: 150,
                         Scale: 3.2f
                     );
                        d2.noGravity = true;

                    }



                    base.PostUpdateEquips();
                }

            }
            
        }
        /// <summary>
        /// 跳跃加成只能放这里。
        /// UpdateJumpHeight(IL_031a9) 会把 jumpHeight/jumpSpeed 整体重算，早于它的修改一律被覆盖；
        /// 而 PostUpdateRunSpeeds(IL_04649) 恰好在它之后，且在 JumpMovement(IL_0486f)
        /// 与其余 11 处读取（IL_048f6 ~ IL_0748f）之前。
        /// ⚠ jumpHeight / jumpSpeed 是 static（进程级共享）：单机无碍，
        ///   联机会让所有玩家一起吃到跳跃加成。要按玩家区分请改用 Player.jumpSpeedBoost。
        /// </summary>
        public override void PostUpdateRunSpeeds()
        {
            if (xr > 7200 && xr <= 9720)
            {
                // 注意：不能写 3 / 2 —— 两个 int 字面量，整数除法结果是 1，等于没乘
                Player.jumpHeight = (int)(Player.jumpHeight * 1.5f);
                Player.jumpSpeed *= 1.5f;
            }
        }
        public override void OnRespawn()
        {
            xr = 0;
            base.OnRespawn();
        }
        public override void OnEnterWorld()
        {
            xr = 0;
            base.OnEnterWorld();
        }
        public override void PostUpdate()
        {
            if(Player.HasBuff(ModContent.BuffType<S1>()) && v == true)
            {
                haseyeshadow = true;
            }
            // 无染料时眼影固定为黑色；有染料时由染料的着色器决定颜色（见 Eye.cs）。
            eyeshadowcolor = Color.Black;

            // 找到装备卷轴的配饰槽，取该槽位染料对应的着色器。
            // Player.dye 与 Player.armor 索引一一对应，配饰槽为 armor[3]~armor[9]。
            for (int i = 3; i <= 9; i++)
            {
                if (Player.armor[i].type != ModContent.ItemType<S>())
                    continue;

                Item dyeItem = Player.dye[i];
                if (!dyeItem.IsAir)
                {
                    eyeshadowShader = GameShaders.Armor.GetShaderIdFromItemId(dyeItem.type);
                }
                break;
            }

            if (xr > 0)
            {
                if (xr > 9720)
                {
                    for (int j = 0; j <= 3; j++)
                    {
                        Dust d2 = Dust.NewDustDirect
                     (
                         Player.position - new Microsoft.Xna.Framework.Vector2(25, -20),
                         Player.width + 50,
                         Player.height,
                         DustID.BlueFlare,
                         SpeedX: Main.rand.NextFloat(-3f, 3f),
                         SpeedY: Main.rand.NextFloat(-3f, 3f),
                         Alpha: 150,
                         Scale: 2.8f
                     );
                        d2.noGravity = true;
                        d2.velocity = new Microsoft.Xna.Framework.Vector2(0, -10);
                    }
                    Player.velocity *= 0;
                    Player.moveSpeed *= 0;
                }
                else if (xr > 7200)
                {
                    if (!Player.HasBuff(ModContent.BuffType<S1>()))
                    {
                        Player.AddBuff(ModContent.BuffType<S1>(), xr - 7200);
                    }
                    // 属性乘区已移到 PostUpdateEquips()（伤害/攻速/移速/防御）
                    // 与 PostUpdateRunSpeeds()（跳跃）—— 放在本方法里它们全部无效。

                    Player.dangerSense = true;
                    Player.scope = true;
                    if (xr % 20 == 0)
                    {
                        for (int j = 0; j <= 5; j++)
                        {
                            Dust d2 = Dust.NewDustDirect
                         (
                             Player.position,
                             Player.width,
                             Player.height,
                             DustID.BlueFlare,
                             SpeedX: Main.rand.NextFloat(-3f, 3f),
                             SpeedY: Main.rand.NextFloat(-3f, 3f),
                             Alpha: 150,
                             Scale: 2.0f

                         );
                            d2.noGravity = true;
                            d2.velocity = new Microsoft.Xna.Framework.Vector2(0, -2);
                        }



                    }
                    if (xr == 7201)
                    {
                        Player.AddBuff(ModContent.BuffType<S2>(), 7205);

                    }
                }
                else
                {
                    if (!Player.HasBuff(ModContent.BuffType<S2>()))
                    {
                        Player.AddBuff(ModContent.BuffType<S2>(), xr - 1);
                    }
                }
                xr -= 1;
            }
            base.PostUpdate();
        }
        public override void ResetEffects()
        {

            hass = false;
            haseyeshadow = false;
            v = false;
            eyeshadowShader = 0;

        }
    }
}
