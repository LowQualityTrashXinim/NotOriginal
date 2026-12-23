using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class LensOfTheLastCut : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Precision;
		public override int Tier => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HonedLens>().AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
