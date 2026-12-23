using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utils;

namespace NotOriginal.Content.Items.Accessories.Aegis
{
	public class BastionOfTheLastLight : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			AegisPlayer a = player.GetModPlayer<AegisPlayer>();
			PlayerStatsHandle s = player.ModPlayerStats();
			a.barrierMax += 120f;
			a.barrierBlock *= 1.4f;
			a.barrierDelay = System.Math.Min(a.barrierDelay, 240);
			a.breakShock = true;
			a.overhealCap = System.Math.Max(a.overhealCap, 60);
			a.overhealDecay = System.Math.Max(a.overhealDecay, 45);
			s.LifeSteal += 0.015f;
			s.LifeSteal.Flat += 0.01f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AegisBulwark>().AddIngredient<SanguineReliquary>().AddIngredient(ItemID.BeetleHusk, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
