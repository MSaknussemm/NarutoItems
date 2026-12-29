using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using NarutoItems.Buffs;


namespace NarutoItems.Content.Items
{
    public class S : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 60;
            Item.useTime = 30;
            Item.value = Item.sellPrice(0, 0, 0, 0);
            Item.rare = ItemRarityID.Expert;
            Item.accessory = true;
         
        }
    
       
        public override bool AltFunctionUse(Player player) => true;


        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<Player1>().hass = true;
            int l = player.statLifeMax2;
            player.statLifeMax2 += l / 10;
            if (hideVisual == false)
            {
                player.GetModPlayer<Player1>().v = true;
            }
            base.UpdateAccessory(player, hideVisual);
        }


        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 9);
            recipe.AddIngredient(ItemID.SoulofNight, 9);
            recipe.AddIngredient(ItemID.Ectoplasm, 9);
            recipe.AddIngredient(ItemID.Book, 1);
            recipe.AddTile(TileID.CrystalBall);
            recipe.Register();

        }
    }
}
