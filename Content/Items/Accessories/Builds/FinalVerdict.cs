using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class FinalVerdict : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Executioner;
		public override int Tier => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GallowsBrand>().AddIngredient(ItemID.SpectreBar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
