using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class AntColonyJar : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.antJar = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bottle).AddIngredient<Heartwood>(6).AddIngredient(ItemID.DirtBlock, 20).AddTile(TileID.WorkBenches).Register();
		}
	}
}
