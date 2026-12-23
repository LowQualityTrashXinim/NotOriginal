using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Alchemy
{
	public class LongBrewFlask : ModItem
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
			s.BuffTime += 1f;
			s.HealEffectiveness -= 0.5f;
			player.GetModPlayer<AlchemyPlayer>().longBrew = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bottle, 3).AddIngredient(ItemID.Moonglow, 3).AddIngredient(ItemID.Waterleaf, 3).AddIngredient(ItemID.Blinkroot, 3).AddTile(TileID.Bottles).Register();
		}
	}
}
