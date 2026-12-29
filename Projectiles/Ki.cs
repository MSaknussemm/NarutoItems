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
    public class Ki : ModProjectile
    {

        private int frame = 0;
        private int frameCounter = 0;
        private const int FrameSpeed = 3;
        private const int TotalFrames = 16;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = TotalFrames;
        }
        public override void SetDefaults()
        {
            Projectile.width = 560;
            Projectile.height = 560;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 9999;
            Projectile.timeLeft = 46;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Generic;
        }

        public override void AI()
        {

            AnimateProjectile();

            foreach (NPC npc in Main.npc)
            {

                if (npc.active && !npc.friendly && npc.Distance(Projectile.Center) < 180 && npc.type != NPCID.PumpkingBlade && npc.type != NPCID.CultistTablet && npc.type != NPCID.DD2LanePortal && npc.type != NPCID.MartianSaucer && npc.immortal != true && npc.type != NPCID.PirateShip)
                {
                 
                    NPC.HitInfo hit1 = new NPC.HitInfo()
                    {
                        DamageType = DamageClass.Generic,
                        Damage = 300
                       


                    };

                    npc.StrikeNPC(hit1);
                    int m = npc.lifeMax;
                    m = m / 600;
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
                if (npc.active && !npc.friendly && npc.Distance(Projectile.Center) < 170 && npc.type != NPCID.PumpkingBlade && npc.type != NPCID.CultistTablet && npc.type != NPCID.DD2LanePortal)
                {
                    npc.velocity = Vector2.Zero;
                }
               else  if (npc.active && !npc.friendly && npc.Distance(Projectile.Center) < 1000 && npc.boss != true && npc.type != NPCID.PumpkingBlade && npc.type != NPCID.CultistTablet && npc.type != NPCID.DD2LanePortal)
                {
                    {
                        Vector2 d = Projectile.Center - npc.position;
                        float l = d.Length();
                        Vector2 dis = d / l;
                        float len = l * l;
                        float a = 70000 / len;
                        npc.velocity += a * dis;


                    }
                }
                else if (npc.active && !npc.friendly && npc.Distance(Projectile.Center) < 1000 && npc.boss == true && npc.type != NPCID.PumpkingBlade && npc.type != NPCID.CultistTablet && npc.type != NPCID.DD2LanePortal)
                {
                    {
                        Vector2 d = Projectile.Center - npc.position;
                        float l = d.Length();
                        Vector2 dis = d / l;
                        float len = l * l;
                        float a = 12000 / len;
                        npc.velocity += a * dis;


                    }

                }

                foreach (Projectile proj in Main.projectile)
                {
                    if (proj.active && proj.hostile && proj.Distance(Projectile.Center) < 170)
                    {
                        proj.Kill();
                    }
                    if (proj.active && proj.hostile && proj.Distance(Projectile.Center) < 800)
                    {
                        Vector2 d = Projectile.Center - proj.position;
                        float l = d.Length();
                        Vector2 dis = d / l;
                        float len = l * l;
                        float a = 7000 / len;
                        proj.velocity += a * dis;

                    }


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