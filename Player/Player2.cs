using NarutoItems.Buffs;
using NarutoItems.Content.Items;
using NarutoItems.Projectiles;
using NarutoItems.Systems;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;
namespace NarutoItems
{
    // Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
    public class Player2 : ModPlayer
    {
        public override void PostUpdateEquips()
        {
            
                for (int X = 0; X < 10; X++)
                {
                    Item it = Player.inventory[X];
                    if (!it.IsAir && it.type == ModContent.ItemType<Kamui>())
                    {
                        if (NarutoItems.key4.JustPressed && !Player.HasBuff(ModContent.BuffType<K00>()))
                        {

                           
                            SoundEngine.PlaySound(SoundID.Item84);
                            
                            Player.AddBuff(ModContent.BuffType<K0>(), 130);
                            
                            shoot1();
                        }

                        else if (NarutoItems.key2.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && Player.statLife > Player.statLifeMax2 /4)
                        {int x = Player.statLifeMax2 / 4;
                            if(Player.statLife > x)
                            {
                                Player.statLife -= x;

                            }
                            else
                            {
                                Player.statLife = 1;
                            }
                                Player.statLife -= x;
                            shoot();
                            Player.AddBuff(ModContent.BuffType<K00>(), 60);
                        }
                        else if (NarutoItems.key3.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && !Player.HasBuff(ModContent.BuffType<R>()))
                        {
                           
                            shoot2();
                            Player.AddBuff(ModContent.BuffType<K00>(), 60);
                            Player.AddBuff(ModContent.BuffType<R>(), 480);
                        }
                        else if (NarutoItems.key6.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && !Player.HasBuff(ModContent.BuffType<K00>()))
                        {

                            shoot3();
                            Player.AddBuff(ModContent.BuffType<K00>(), 180);
                        Player.immune = true;
                        Player.immuneTime = 30;
                    }

                    }
                else if (!it.IsAir && it.type == ModContent.ItemType<KamuiL>())
                {
                 

                     if (NarutoItems.key2.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && Player.statLife > Player.statLifeMax2 / 4)
                    {
                        int x = Player.statLifeMax2 / 4;
                        if (Player.statLife > x)
                        {
                            Player.statLife -= x;

                        }
                        else
                        {
                            Player.statLife = 1;
                        }
                        Player.statLife -= x;
                        shoot();
                        Player.AddBuff(ModContent.BuffType<K00>(), 60);
                    }
                    else if (NarutoItems.key3.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && !Player.HasBuff(ModContent.BuffType<R>()))
                    {

                        shoot2();
                        Player.AddBuff(ModContent.BuffType<K00>(), 60);
                        Player.AddBuff(ModContent.BuffType<R>(), 480);
                    }
                }
                else if (!it.IsAir && it.type == ModContent.ItemType<KamuiR>())
                {
                    if (NarutoItems.key4.JustPressed && !Player.HasBuff(ModContent.BuffType<K00>()))
                    {


                        SoundEngine.PlaySound(SoundID.Item84);

                        Player.AddBuff(ModContent.BuffType<K0>(), 130);

                        shoot1();
                    }

                    else if (NarutoItems.key3.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && !Player.HasBuff(ModContent.BuffType<R>()))
                    {

                        shoot2();
                        Player.AddBuff(ModContent.BuffType<K00>(), 60);
                        Player.AddBuff(ModContent.BuffType<R>(), 480);
                    }
                    else if (NarutoItems.key6.JustPressed && !Player.HasBuff(ModContent.BuffType<K0>()) && !Player.HasBuff(ModContent.BuffType<K00>()))
                    {

                        shoot3();
                        Player.AddBuff(ModContent.BuffType<K00>(), 180);
                        Player.immune = true;
                        Player.immuneTime = 30;
                    }

                }
            }

            


        }
        private void shoot()
        {
            SoundEngine.PlaySound(SoundID.Item84);
            Vector2 target = Main.MouseWorld;
            Projectile.NewProjectile(Player.GetSource_FromThis(), target, Vector2.Zero, ModContent.ProjectileType<Ki>(), 0, 0, Player.whoAmI);

        }
        private void shoot1()
        {
            
            Vector2 target = Player.Center ;
            Projectile.NewProjectile(Player.GetSource_FromThis(), target, Vector2.Zero, ModContent.ProjectileType<Kj>(), 0, 0, Player.whoAmI);

        }
        private void shoot2()
        {
            SoundEngine.PlaySound(SoundID.Item84);
            Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, Vector2.Zero, ModContent.ProjectileType<Kl11>(), 0, 0, Player.whoAmI);
           

        }
        private void shoot3()
        {
            SoundEngine.PlaySound(SoundID.Item84);
            Vector2 target = Player.Center + new Vector2 (0,-15);
            Projectile.NewProjectile(Player.GetSource_FromThis(), target, Vector2.Zero, ModContent.ProjectileType<Kl1>(), 0, 0, Player.whoAmI);

        }
        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (Player.HasBuff(ModContent.BuffType<K0>()) == true)
            {
                return true;

            }
            return base.FreeDodge(info);
        }

    }
}
