using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Alchemy
{
	public class PlagueCenser : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			PlayerStatsHandle s = player.ModPlayerStats();
			s.DebuffTime += 0.5f;
			s.DebuffDamage += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bottle, 1).AddIngredient(ItemID.VialofVenom, 5).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.Bottles).Register();
		}
	}
}
