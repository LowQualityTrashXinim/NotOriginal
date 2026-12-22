using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Placeable
{
	/// <summary>Found only in the Relic shrines (break the altar to take it with you).</summary>
	public class RelicAltarItem : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<RelicAltar>());
			Item.width = 32;
			Item.height = 22;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 2);
		}
	}
}
