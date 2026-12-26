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
	/// <summary>Use: gives you +2 Amount and +20% Tempo for 8s.</summary>
	public class LunarAstrolabe : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Amount, 2f, 8f) | Kit.Boost(p, Stat.Tempo, 0.2f, 8f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PixieDust, 12).AddIngredient(ItemID.SoulofFlight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
