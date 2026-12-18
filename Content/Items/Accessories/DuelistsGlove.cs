using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class DuelistsGlove : W5Accessory
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave5Player w5) => w5.duelist = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(8).AddIngredient(ItemID.Leather, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
