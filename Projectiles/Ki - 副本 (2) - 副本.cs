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
    public class Kl11 : ModProjectile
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
            Player o = Main.player[Projectile.owner];
            AnimateProjectile();
            if(Projectile.timeLeft == 2)
            {
                TeleportPlayer();
                Projectile.NewProjectile(o.GetSource_FromThis(), o.Center, Vector2.Zero, ModContent.ProjectileType<Kl>(), 0, 0, o.whoAmI);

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
        private void TeleportPlayer()
        {
            Player o = Main.player[Projectile.owner];
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item8, o.position);
            o.Teleport(Main.MouseWorld, 45);
            o.velocity = Vector2.Zero;
            o.immune = true;
            o.immuneTime = 30;

        }
    }
    }