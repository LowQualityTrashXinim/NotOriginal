using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class MagpieFeather : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave5Player w5) => w5.magpie = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(6).AddIngredient(ItemID.Feather, 5).AddTile(TileID.WorkBenches).Register();
		}
	}
}
