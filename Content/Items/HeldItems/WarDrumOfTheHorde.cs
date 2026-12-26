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
	/// <summary>Use: drags non-boss enemies within 30 tiles to you and gives you +12 defense and +30% Thorns for 6s.</summary>
	public class WarDrumOfTheHorde : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Pull(p, 30f) | Kit.Boost(p, Stat.Defense, 12f, 6f) | Kit.Boost(p, Stat.Thorns, 0.3f, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 1f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
