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
    public class K00 : ModBuff
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = false;


        }

    }
}