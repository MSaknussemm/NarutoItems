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
    public class Kl : ModProjectile
    {
        private int frame = 0;
        private int frameCounter = 0;
        private const int FrameSpeed = 5;
        private const int TotalFrames = 6;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = TotalFrames;
        }
        public override void SetDefaults()
        {
            Projectile.width = 420;
            Projectile.height = 420;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 9999;
            Projectile.timeLeft = 28;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Generic;
        }
    
        public override void AI()
        {

            AnimateProjectile();

            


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