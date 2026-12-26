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
	/// <summary>Use: leaves a dome of 14 tiles for 6s that destroys enemy projectiles and gives you +20 defense and +10% damage reduction for 6s.</summary>
	public class SolarBastionBanner : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Cooldown => 18;

		protected override bool Use(Player p) {
			return Kit.Ward(p, 14f, 6f) | Kit.Boost(p, Stat.Defense, 20f, 6f) | Kit.Boost(p, Stat.Resist, 0.1f, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
