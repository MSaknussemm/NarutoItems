using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework.Input;

namespace NarutoItems.Systems
{
    public class TeleportKeySystem : ModSystem
    {
        public static bool TeleportRequested0 { get; private set; }
         public static bool TeleportRequested1 { get; private set; }
        public static bool TeleportRequested2 { get; private set; }
        public static bool TeleportRequested3 { get; private set; }
        public static bool TeleportRequested4 { get; private set; }
        public static bool TeleportRequested5 { get; private set; }

        public static int numm = 0;
        public override void PostUpdateEverything()
        {

            if (Main.netMode == NetmodeID.Server)
                return;

 

            if (NarutoItems.key1.JustPressed )
            {
                if(numm == 1)
                {
                    TeleportRequested0 = true;
          
                }
                else if (numm == 2)
                {
                    TeleportRequested1 = true;
                 
                }
                else if (numm == 3)
                {
                    TeleportRequested2 = true;
                  
                }
                else if (numm == 4)
                {
                    TeleportRequested3 = true;

                }
                else if (numm == 5)
                {
                    TeleportRequested4 = true;

                }
                else if (numm == 0)
                {
                    TeleportRequested5 = true;

                }




            }
            else
            {
                TeleportRequested0 = false;
                TeleportRequested1 = false;
                TeleportRequested2 = false;
                TeleportRequested3 = false;
                TeleportRequested4 = false;
                TeleportRequested5 = false;
            }
               
        }

        public override void OnWorldUnload()
        {
            TeleportRequested0 = false;
            TeleportRequested1 = false;
            TeleportRequested2 = false;
            TeleportRequested3 = false;
            TeleportRequested4 = false;
            TeleportRequested5 = false;
        }
    }
}