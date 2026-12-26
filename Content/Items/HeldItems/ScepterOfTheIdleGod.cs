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
	/// <summary>Use: gives you +3 Amount and +40% Might for 8s.</summary>
	public class ScepterOfTheIdleGod : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Cooldown => 18;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Amount, 3f, 8f) | Kit.Boost(p, Stat.Might, 0.4f, 8f);
		}

		public override void UpdateHeld(Player p) {
			if (Kit.Idle(p)) { Kit.Give(p, Stat.Might, 0.3f); Kit.Give(p, Stat.Tempo, 0.2f); }
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
