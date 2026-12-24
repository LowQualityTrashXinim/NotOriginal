using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Tiles.Roguelike
{
	/// <summary>The barrier that closes a boss room during the fight. Can't be broken; the run removes it when the fight ends.</summary>
	public class BossSeal : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = false;
			Main.tileLighted[Type] = true;
			MinPick = int.MaxValue;
			AddMapEntry(new Color(170, 90, 230));
		}

		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
		public override bool CanExplode(int i, int j) => false;
		public override bool CanDrop(int i, int j) => false;

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.5f + 0.2f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f + i * 0.5f);
			r = 0.6f * pulse;
			g = 0.25f * pulse;
			b = 0.9f * pulse;
		}
	}
}
