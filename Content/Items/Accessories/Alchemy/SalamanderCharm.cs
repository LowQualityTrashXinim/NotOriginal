using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Alchemy
{
	public class SalamanderCharm : ModItem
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
			s.list_AddBuff.Add(ModContent.GetInstance<AlchemyRule_Fireproof>());
			s.TakenDamage += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 10).AddIngredient(ItemID.Fireblossom, 5).AddIngredient(ItemID.HellstoneBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
