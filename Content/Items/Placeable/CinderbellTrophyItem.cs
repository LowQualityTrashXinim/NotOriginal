using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Placeable
{
	public class CinderbellTrophyItem : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<CinderbellTrophy>());
			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}
