using Microsoft.Xna.Framework;
using Mono.Cecil;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NarutoItems.Projectiles;
using Microsoft.Xna.Framework.Graphics;

namespace NarutoItems.Buffs
{
    public class S2 : ModBuff
    {

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;


        }
        public override void Update(Player player, ref int buffIndex)
        {

           
          
                player.statDefense += 0;
                
           
         
        }
    }
}