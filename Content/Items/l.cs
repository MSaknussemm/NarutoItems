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
    public class l : ModItem
    {
        
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 64;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.rare = ItemRarityID.Pink;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.Generic;
            Item.damage = 265;
            Item.knockBack = 30f;
            Item.shoot = ModContent.ProjectileType<lsg>();
            Item.shootSpeed = 30f;
            Item.channel = true;
            Item.autoReuse = false;
        }


        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Vector2 p = player.Center;
            Projectile.NewProjectile(source, p, velocity, type, damage, knockback, player.whoAmI);
            SoundEngine.PlaySound(SoundID.DD2_BookStaffTwisterLoop);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.SoulofLight, 3)
                .AddIngredient(ItemID.SoulofNight, 3)
                .AddTile(TileID.CrystalBall)
                .Register();
        }
    }
}

