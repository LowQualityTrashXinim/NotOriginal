using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Aegis
{
	public class SanguineReliquary : ModItem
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
			a.overhealCap = System.Math.Max(a.overhealCap, 60);
			a.overhealDecay = System.Math.Max(a.overhealDecay, 45);
			s.LifeSteal += 0.015f;
			s.LifeSteal.Flat += 0.01f; // the stat system only steals when LifeSteal.ApplyTo(0) > 0
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BrimmingChalice>().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
