using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NarutoItems.Content.Items;
using Microsoft.Xna.Framework.Input;


namespace NarutoItems.Systems
{
    public class TeleportKeySystem2 : ModSystem
    {
        public static bool TeleportRequested { get; private set; }
        private static bool _keyPressedLastFrame;

        public override void PostUpdateEverything()
        {

            if (Main.netMode == NetmodeID.Server)
                return;


            KeyboardState keyboardState = Keyboard.GetState();
            bool keyPressed = keyboardState.IsKeyDown(Keys.G);


            if (keyPressed )
            {
                TeleportRequested = true;
            }
            else
            {
                TeleportRequested = false;
            }
           
        }

        public override void OnWorldUnload()
        {

            TeleportRequested = false;
            _keyPressedLastFrame = false;
        }
    }
}