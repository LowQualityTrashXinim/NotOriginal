using Terraria;
using Terraria.ID;
using NotOriginal.Common.Global;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class FanSplitter : Splitter
	{
		public override float DamageMult => 0.5f;

		public override void Request(PlayerStatsHandle stats) => stats.Request_ShootSpreadExtra(2, 24f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
