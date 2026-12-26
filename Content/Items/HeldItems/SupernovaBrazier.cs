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
	/// <summary>Use: releases a fire blast around you, dealing 272 damage within 26 tiles, inflicting 8 Burn.</summary>
	public class SupernovaBrazier : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Power(p, 5, 1.6f, W5Style.Fire, Affliction.Burn, 8), 26f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.2f, () => Kit.Miasma(p, 16f, Affliction.Burn, 3, 5));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.LunarTabletFragment, 8).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
