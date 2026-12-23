using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class GallowsBrand : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Executioner;
		public override int Tier => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HeadsmansToken>().AddIngredient(ItemID.SoulofFright, 5).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
