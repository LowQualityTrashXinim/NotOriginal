using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class TinderBox : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(silver: 50);
		protected override void Set(Wave5Player w5) => w5.tinderBox = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Torch, 15).AddIngredient(ItemID.Wood, 10).AddTile(TileID.WorkBenches).Register();
		}
	}
}
