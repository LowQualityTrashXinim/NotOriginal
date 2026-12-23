using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class BriarBand : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Bramble;
		public override int Tier => 1;
		protected override int Defense => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Stinger, 6).AddIngredient(ItemID.JungleSpores, 8).AddIngredient(ItemID.Vine, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
