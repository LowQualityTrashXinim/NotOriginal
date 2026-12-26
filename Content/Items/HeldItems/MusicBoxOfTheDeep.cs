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
	/// <summary>Use: releases a water blast around you, dealing 39 damage within 16 tiles.</summary>
	public class MusicBoxOfTheDeep : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Power(p, 2, 1.4f, W5Style.Water), 16f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Tempo, 0.18f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SharkFin, 3).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
