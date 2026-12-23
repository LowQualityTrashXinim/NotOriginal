using Terraria;
using Terraria.ID;
using NotOriginal.Common.Global;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ShatterPrism : Splitter
	{
		public override float DamageMult => 0.85f;

		public override void Request(PlayerStatsHandle stats) => stats.ScatterShot += 3; // a shot starts at -1, so this gives 2 shards

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.SoulofLight, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
