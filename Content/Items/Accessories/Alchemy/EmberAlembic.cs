using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Alchemy
{
	public class EmberAlembic : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			PlayerStatsHandle s = player.ModPlayerStats();
			s.list_AddBuff.Add(ModContent.GetInstance<AlchemyRule_Ember>());
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bottle, 1).AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Bottles).Register();
		}
	}
}
