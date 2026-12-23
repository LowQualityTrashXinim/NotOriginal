using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class WispVeil : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Phantom;
		public override int Tier => 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Cobweb, 30).AddIngredient(ItemID.Silk, 8).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.Loom).Register();
		}
	}
}
