using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Placeable
{
	public class HeraldTrophyItem : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<HeraldTrophy>());
			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}
