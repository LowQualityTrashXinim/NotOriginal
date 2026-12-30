using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Tiles.MirageHall
{
	/// <summary>Both look exactly like the sandstone brick around them. Only exist in the Mirage Hall, where nothing can be dug.</summary>
	public abstract class HallBlock : ModTile
	{
		public override string Texture => "Terraria/Images/Tiles_" + TileID.SandstoneBrick;
		protected abstract bool Solid { get; }

		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = Solid;
			Main.tileBlockLight[Type] = true;
			Main.tileBrick[Type] = true;
			Main.tileMerge[Type][TileID.SandstoneBrick] = true;
			Main.tileMerge[TileID.SandstoneBrick][Type] = true;
			DustType = DustID.Sand;
			// The same on the map, or it would tell.
			AddMapEntry(new Color(190, 171, 94));
		}
	}

	/// <summary>Holds you, and casts a shadow.</summary>
	public class HallStone : HallBlock
	{
		protected override bool Solid => true;
		public override void PostSetDefaults() {
			int other = ModContent.TileType<MirageStone>();
			Main.tileMerge[Type][other] = Main.tileMerge[other][Type] = true;
		}
	}

	/// <summary>Isn't there.</summary>
	public class MirageStone : HallBlock
	{
		protected override bool Solid => false;
	}
}
