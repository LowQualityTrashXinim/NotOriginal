using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: leaves a dome of 9 tiles for 4s that destroys enemy projectiles.</summary>
	public class VillageWatchBanner : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Cooldown => 18;

		protected override bool Use(Player p) {
			return Kit.Ward(p, 9f, 4f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
			Kit.Give(p, Stat.Regen, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Silk, 6).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Silk, 6).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
