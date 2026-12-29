using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Terraria.Audio;
using Terraria.DataStructures;
using NarutoItems.Systems;
using System;
using Terraria.GameContent.UI;

namespace NarutoItems.Projectiles
{
    public class Hi6 : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 38;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = 99;
            Projectile.timeLeft = 9999999;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            
            Projectile.light = 2.0f;
        }

        public bool x = false;

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
      
            Player o = Main.player[Projectile.owner];
            CombatText.NewText(o.getRect(), Color.Silver, "!!!", true);
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    DustID.SilverFlame, oldVelocity.X * 0.5f, oldVelocity.Y * 0.5f);
            }
            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item37);
            x = true;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            return false;
        }


        public override void AI()
        {
            if(x == true)
            {
                Projectile.tileCollide = false;
                Projectile.velocity = Vector2.Zero;
            }
            else
            {
            Projectile.velocity *= 0.994f;


            Projectile.rotation = Projectile.velocity.ToRotation() ;



                
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    DustID.SilverFlame, Projectile.velocity.X * 0.25f,
                    Projectile.velocity.Y * 0.25f, 150, default, 2.4f);
                
            }
                


            if (Main.myPlayer == Projectile.owner && TeleportKeySystem.TeleportRequested5)
            {
                TeleportPlayer();

            }
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Confused, 180);
            target.AddBuff(BuffID.Slow, 180);
            base.OnHitNPC(target, hit, damageDone);
        }
        private void TeleportPlayer()
        {
            Player player = Main.player[Projectile.owner];


            for (int i = 0; i < 30; i++)
            {
                Dust.NewDust(player.position, player.width, player.height,
                    DustID.SilverFlame, 0f, 0f, 150, default, 2.4f);
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height,
                    DustID.SilverFlame, 0f, 0f, 150, default, 2.4f);
            }


            Terraria.Audio.SoundEngine.PlaySound(SoundID.Item18, player.position);


            player.Teleport(Projectile.Center, 20);
            player.velocity = Vector2.Zero;


            player.immune = true;
            player.immuneTime = 20;


            Projectile.Kill();
            TeleportKeySystem.numm = 5;

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null,
                    0, player.whoAmI, Projectile.Center.X, Projectile.Center.Y, 1);
            }
        }
    }
}