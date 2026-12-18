using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class HuntersSnare : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave5Player w5) => w5.hunterSnare = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(8).AddIngredient(ItemID.Rope, 30).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
