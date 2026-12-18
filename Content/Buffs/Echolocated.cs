using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Applied by the Echolocation Potion's pulse. The enemy glows so you can see it in the dark.</summary>
	public class Echolocated : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
		}
	}
}
