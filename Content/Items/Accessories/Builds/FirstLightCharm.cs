using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class FirstLightCharm : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Opener;
		public override int Tier => 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Daybloom, 3).AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Feather, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
