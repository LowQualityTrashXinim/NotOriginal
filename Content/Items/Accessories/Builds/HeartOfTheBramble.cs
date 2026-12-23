using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class HeartOfTheBramble : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Bramble;
		public override int Tier => 3;
		protected override int Defense => 10;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ThornmailClasp>().AddIngredient(ItemID.TurtleShell, 1).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
