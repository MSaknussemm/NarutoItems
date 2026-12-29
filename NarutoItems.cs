using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;

namespace NarutoItems
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class NarutoItems : Mod
    {
        public static ModKeybind key1 { get; private set; }
        public static ModKeybind key2 { get; private set; }
        public static ModKeybind key3 { get; private set; }
        public static ModKeybind key4 { get; private set; }
        public static ModKeybind key5 { get; private set; }
        public static ModKeybind key6 { get; private set; }

        public override void Load()
        {
 
            key1 = KeybindLoader.RegisterKeybind(this, "Hiraishin teleport", "J");
            key2 = KeybindLoader.RegisterKeybind(this, "Kamui twist", "Y");
            key3 = KeybindLoader.RegisterKeybind(this, "Kamui teleport", "G");
            key4 = KeybindLoader.RegisterKeybind(this, "Kamui virtualization", "V");
            key6 = KeybindLoader.RegisterKeybind(this, "Kamui absorb", "C");
            key5 = KeybindLoader.RegisterKeybind(this, "Sennin mode", "Q");
            base.Load();
        }
        public override void Unload()
        {
          
            key1 = null;
            key2 = null;
            key3 = null;
            key4 = null;
            key5 = null;
            key6 = null;
            base.Unload();
        }

    }
}
