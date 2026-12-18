using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class PolymathsSpark : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int Value => Item.sellPrice(gold: 25);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.polymathSpark = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(10).AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentVortex, 3)
				.AddIngredient(ItemID.FragmentNebula, 3).AddIngredient(ItemID.FragmentStardust, 3).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
