using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class HeadsmansToken : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Executioner;
		public override int Tier => 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Shackle, 1).AddTile(TileID.Anvils).Register();
		}
	}
}
