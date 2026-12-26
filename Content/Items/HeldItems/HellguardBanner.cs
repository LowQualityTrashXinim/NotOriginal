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
	/// <summary>Use: releases a fire blast around you, dealing (28 + 300% of your defense) damage within 12 tiles, inflicting 3 Burn and throwing enemies back.</summary>
	public class HellguardBanner : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Thorn(p, 2, 2f, W5Style.Fire, Affliction.Burn, 3), 12f, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Thorns, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
