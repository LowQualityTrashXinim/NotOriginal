using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Aegis
{
	public class BrimmingChalice : ModItem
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
			a.overhealCap = System.Math.Max(a.overhealCap, 25);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LifeCrystal).AddIngredient(ItemID.Ruby, 2).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
