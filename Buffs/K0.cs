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
    public class K0 : ModBuff
    {

        public override void Update(NPC npc, ref int buffIndex)
        {
            float x = npc.velocity.X;
            float y = npc.velocity.Y;
            npc.velocity.X = x / 8;
            npc.velocity.Y = y / 8;

            base.Update(npc, ref buffIndex);
        }
        public override void Update(Player player, ref int buffIndex)
        {
            player.immune = true;
            player.immuneTime = 2;
            player.GetDamage(DamageClass.Generic) *= 0;
            player.noItems = true;
            player.stealth = 0.99f;
            if (player.buffTime[buffIndex] == 5)
            {
                player.AddBuff(ModContent.BuffType<K00>(), 240);
            }
        }
    }
}