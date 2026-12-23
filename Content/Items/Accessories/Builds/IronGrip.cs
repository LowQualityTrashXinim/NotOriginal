using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories.Builds
{
	public class IronGrip : BuildAccessory
	{
		public override BuildLine Line => BuildLine.Steady;
		public override int Tier => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SteadyGrip>().AddIngredient(ItemID.SpiderFang, 8).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
