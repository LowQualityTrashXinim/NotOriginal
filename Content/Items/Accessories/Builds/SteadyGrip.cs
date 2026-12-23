using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class SteadyGrip : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Steady;
		public override int Tier => 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Leather, 5).AddRecipeGroup(RecipeGroupID.IronBar, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
