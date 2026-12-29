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
    public class Kj : ModProjectile
    {

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.penetrate = 9999;
            Projectile.timeLeft = 120;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Generic;
        }
        public override void SetStaticDefaults()
        {
           
            base.SetStaticDefaults();
        }
        public override void AI()
        {
            Player o = Main.player[Projectile.owner];
            Projectile.Center = o.Center ;

        }
      

        }
    }