using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Aegis
{
	public class AegisBand : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			AegisPlayer a = player.GetModPlayer<AegisPlayer>();
			PlayerStatsHandle s = player.ModPlayerStats();
			a.barrierMax += 20f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Sapphire, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
