using NarutoItems.Buffs;
using NarutoItems.Projectiles;
using NarutoItems.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace NarutoItems.Content.Items
{
    public class Kamui : ModItem
    {


        public override void SetDefaults()
        {
           
            Item.width = 10;
            Item.height = 10;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.EatFood;
            Item.knockBack = 5;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.value = Item.buyPrice(10, 0, 0, 0);
            Item.rare = ItemRarityID.Red;
            Item.noUseGraphic = true;
       
          
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<KamuiL>(), 1);
            recipe.AddIngredient(ModContent.ItemType<KamuiR>(), 1);
            recipe.AddTile(TileID.DemonAltar);
            recipe.Register();
        }

       
    }
}