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
	/// <summary>Use: releases a fire blast around you, dealing 28 damage within 14 tiles, inflicting 5 Burn.</summary>
	public class HellfireBrazier : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Power(p, 2, 1f, W5Style.Fire, Affliction.Burn, 5), 14f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Miasma(p, 10f, Affliction.Burn, 1, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
