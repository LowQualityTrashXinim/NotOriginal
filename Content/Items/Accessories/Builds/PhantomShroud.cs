using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class PhantomShroud : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Phantom;
		public override int Tier => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispVeil>().AddIngredient(ItemID.UnicornHorn, 1).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
