using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class KeenLens : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Precision;
		public override int Tier => 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 4).AddIngredient(ItemID.Glass, 10).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
