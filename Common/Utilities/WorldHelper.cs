using Terraria;

namespace NotOriginal.Common.Utilities
{
	public static class WorldHelper
	{
		/// <summary>Finds the top of the first solid tile at or below startY (searches 10 tiles up and 25 down).</summary>
		public static bool TryFindGround(float worldX, float startY, out float groundY) {
			int tx = (int)(worldX / 16f);
			int startTy = (int)(startY / 16f) - 10;
			for (int ty = startTy; ty < startTy + 35; ty++) {
				if (!WorldGen.InWorld(tx, ty, 2)) {
					break;
				}
				Tile tile = Main.tile[tx, ty];
				Tile above = Main.tile[tx, ty - 1];
				if (tile.HasTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]) && !tile.IsActuated
					&& !(above.HasTile && Main.tileSolid[above.TileType] && !above.IsActuated)) {
					groundY = ty * 16f;
					return true;
				}
			}
			groundY = 0f;
			return false;
		}
	}
}
