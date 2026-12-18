using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories
{
	public class EventHorizon : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 12);
		protected override void Set(Wave5Player w5) => w5.eventHorizon = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 10).AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.FragmentVortex, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
