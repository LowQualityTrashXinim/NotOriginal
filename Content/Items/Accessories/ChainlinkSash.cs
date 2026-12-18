using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class ChainlinkSash : W5Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1, silver: 50);
		protected override void Set(Wave5Player w5) => w5.chainlink = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(10).AddIngredient(ItemID.Chain, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
