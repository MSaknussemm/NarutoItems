using NarutoItems.Buffs;
using NarutoItems.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace NarutoItems.Projectiles
{
    public class Kl1 : ModProjectile
    {
        private int frame = 0;
        private int frameCounter = 0;
        private const int FrameSpeed = 8;
        private const int TotalFrames = 6;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = TotalFrames;
        }
        public override void SetDefaults()
        {
            Projectile.width = 540;
            Projectile.height = 540;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 9999;
            Projectile.timeLeft = 47;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void AI()
        {
            
            Player o = Main.player[Projectile.owner];
            Projectile.Center = o.Center + new Vector2(0, -15);
            AnimateProjectile();
            foreach (NPC npc in Main.npc)
            {

                if (npc.active && !npc.friendly && npc.Distance(Projectile.Center) < 115 && npc.type != NPCID.PumpkingBlade && npc.type != NPCID.CultistTablet && npc.type != NPCID.DD2LanePortal && npc.type != NPCID.MartianSaucer && npc.immortal != true && npc.type != NPCID.PirateShip)
                {

                    NPC.HitInfo hit1 = new NPC.HitInfo()
                    {
                        DamageType = DamageClass.Generic,
                        Damage = 100



                    };
                    npc.StrikeNPC(hit1);
                int m = npc.lifeMax;
                m = m / 1000;
                if (npc.life > 1 * m)
                {
                    npc.life -= 1 * m;

                }
                else
                {
                    npc.life = 1;
                    NPC.HitInfo instantkillhit = new NPC.HitInfo()
                    {


                        InstantKill = true,

                    };
                    npc.StrikeNPC(instantkillhit);



                }
                npc.AddBuff(ModContent.BuffType<K0>(), 6);

                }
               

            }
            foreach (Projectile proj in Main.projectile)
            {
                if (proj.active && proj.hostile && proj.Distance(Projectile.Center) < 90)
                {
                    proj.Kill();
                }
          


            }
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
 
    }
    }