using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class UnwaveringGrip : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Steady;
		public override int Tier => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<IronGrip>().AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
