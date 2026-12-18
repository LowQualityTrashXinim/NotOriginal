using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class PointOfOrigin : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 25);
		protected override void Set(Wave5Player w5) => w5.pointOfOrigin = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
