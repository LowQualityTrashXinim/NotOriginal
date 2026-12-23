using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class OvertureCrest : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Opener;
		public override int Tier => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AmbushSigil>().AddIngredient(ItemID.Ectoplasm, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
