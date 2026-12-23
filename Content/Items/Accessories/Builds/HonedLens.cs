using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class HonedLens : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Precision;
		public override int Tier => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<KeenLens>().AddIngredient(ItemID.CrystalShard, 8).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
