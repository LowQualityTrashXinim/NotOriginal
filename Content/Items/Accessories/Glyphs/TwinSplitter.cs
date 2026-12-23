using Terraria;
using Terraria.ID;
using NotOriginal.Common.Global;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class TwinSplitter : Splitter
	{
		public override float DamageMult => 0.65f;

		public override void Request(PlayerStatsHandle stats) => stats.Request_ShootExtra(1, 6f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofLight, 5).AddIngredient(ItemID.SoulofNight, 5).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
