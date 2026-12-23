using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Aegis
{
	public class AegisBulwark : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			AegisPlayer a = player.GetModPlayer<AegisPlayer>();
			PlayerStatsHandle s = player.ModPlayerStats();
			a.barrierMax += 60f;
			a.barrierBlock *= 1.25f;
			a.barrierDelay = System.Math.Min(a.barrierDelay, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AegisBand>().AddIngredient(ItemID.HallowedBar, 6).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
