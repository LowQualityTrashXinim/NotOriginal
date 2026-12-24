using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NotOriginal.Content.Tiles
{
	/// <summary>Crafting station for Blank Runes, every rune and the Runebreaker Chisel. 3x2.</summary>
	public class RuneEtcher : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileTable[Type] = true;
			Main.tileLighted[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(120, 150, 220), CreateMapEntryName());
			DustType = DustID.Stone;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.15f;
			g = 0.25f;
			b = 0.45f;
		}
	}
}
