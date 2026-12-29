using Microsoft.Xna.Framework;
using Mono.Cecil;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NarutoItems.Projectiles;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI;
using System.Globalization;
using NarutoItems.Systems;
namespace NarutoItems.Content.Items
{
    public class Ha : ModItem
    {
        
        public override void SetDefaults()
        {
            Item.width = 100;
            Item.height = 100;
            Item.value = Item.sellPrice(5, 0, 0, 0);
            Item.rare = ItemRarityID.Pink;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Generic;
            Item.damage = 40;
            Item.knockBack = 1f;
            Item.shoot = ModContent.ProjectileType<Projectiles.Hi1>();
            Item.shootSpeed = 28f; 
        }
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse != 2 && Main.mouseRight && !Main.mouseLeft)
            {
                player.altFunctionUse = 2;
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.useStyle = ItemUseStyleID.Shoot;
                Item.UseSound = SoundID.Item18;
            }
            else
            {
                player.altFunctionUse = 1;
                Item.useAnimation = 25;
                Item.useStyle = ItemUseStyleID.Swing;
                Item.UseSound = SoundID.Item18;

            }

            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2 && Main.mouseRight && !Main.mouseLeft )
            {
                int t = 0;
                if (TeleportKeySystem.numm == 1)
                {
                    TeleportKeySystem.numm = 0;
                }
                else if (TeleportKeySystem.numm == 2)
                {
                    TeleportKeySystem.numm = 1;
                }
                else if (TeleportKeySystem.numm == 3)
                {
                    TeleportKeySystem.numm = 2;
                }
                else if (TeleportKeySystem.numm == 4)
                {
                    TeleportKeySystem.numm = 3;
                }
                else if (TeleportKeySystem.numm == 5)
                {
                    TeleportKeySystem.numm = 4;
                }
                else if (TeleportKeySystem.numm == 0)
                {
                    TeleportKeySystem.numm = 5;
                }
                switch (TeleportKeySystem.numm)
                {
                    case 0: t = ModContent.ProjectileType<Projectiles.Hi1>(); break;
                    case 1: t = ModContent.ProjectileType<Projectiles.Hi2>(); break;
                    case 2: t = ModContent.ProjectileType<Projectiles.Hi3>(); break;
                    case 3: t = ModContent.ProjectileType<Projectiles.Hi4>(); break;
                    case 4: t = ModContent.ProjectileType<Projectiles.Hi5>(); break;
                    case 5: t = ModContent.ProjectileType<Projectiles.Hi6>(); break;


                }
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && proj.owner == player.whoAmI &&
                        proj.type == t)

                    {

                        proj.Kill();
                        break;
                    }
                }
                CombatText.NewText(player.getRect(), Color.Red, "!", true);
            }
            else
            {
                int t = 0;
                switch (TeleportKeySystem.numm)
                {
                    case 0: t = ModContent.ProjectileType<Projectiles.Hi1>(); break;
                    case 1: t = ModContent.ProjectileType<Projectiles.Hi2>(); break;
                    case 2: t = ModContent.ProjectileType<Projectiles.Hi3>(); break;
                    case 3: t = ModContent.ProjectileType<Projectiles.Hi4>(); break;
                    case 4: t = ModContent.ProjectileType<Projectiles.Hi5>(); break;
                    case 5: t = ModContent.ProjectileType<Projectiles.Hi6>(); break;


                }
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && proj.owner == player.whoAmI &&
                        proj.type == t)

                    {

                        proj.Kill();
                        break;
                    }
                }
                Projectile.NewProjectile(source, position, velocity, t, damage, knockback, player.whoAmI);

                if (TeleportKeySystem.numm == 1)
                {
                    TeleportKeySystem.numm = 2;
                }
                else if (TeleportKeySystem.numm == 2)
                {
                    TeleportKeySystem.numm = 3;
                }
                else if (TeleportKeySystem.numm == 3)
                {
                    TeleportKeySystem.numm = 4;
                }
                else if (TeleportKeySystem.numm == 4)
                {
                    TeleportKeySystem.numm = 5;
                }
                else if (TeleportKeySystem.numm == 5)
                {
                    TeleportKeySystem.numm = 0;
                }
                else if (TeleportKeySystem.numm == 0)
                {
                    TeleportKeySystem.numm = 1;
                }

            }
            return false;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HallowedBar, 6)
                
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}

