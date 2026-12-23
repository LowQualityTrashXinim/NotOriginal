using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class VeilOfTheUnseen : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Phantom;
		public override int Tier => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PhantomShroud>().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.SoulofSight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
