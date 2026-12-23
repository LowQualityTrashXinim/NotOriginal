using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class ThornmailClasp : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Bramble;
		public override int Tier => 2;
		protected override int Defense => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BriarBand>().AddIngredient(ItemID.PixieDust, 15).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
