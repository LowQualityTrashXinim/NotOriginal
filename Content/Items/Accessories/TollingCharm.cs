using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class TollingCharm : ModAccessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 2);
		protected override void Apply(AccessoryPlayer acc, Player player) => acc.tollingCharm = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.Chain).AddTile(TileID.Hellforge).Register();
		}
	}
}
