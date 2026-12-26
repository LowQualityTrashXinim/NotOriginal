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
	/// <summary>Use: gives you +50% Tempo for 7s.</summary>
	public class MetronomeOfRuin : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Tempo, 0.5f, 7f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Tempo, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
