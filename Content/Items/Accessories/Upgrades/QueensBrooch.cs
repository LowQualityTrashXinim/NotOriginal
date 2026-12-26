using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Queen's Brooch, made from the Hive Brooch.</summary>
	public class QueensBrooch : HiveBrooch
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Wait => 150;
		protected override int Insects => 3;
		protected override float Share => 0.6f;

		protected override void Update(Player p) {
			base.Update(p);
			p.maxMinions++;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HiveBrooch>().AddIngredient(ItemID.ChlorophyteBar, 10).AddIngredient(ItemID.TatteredBeeWing).AddTile(TileID.TinkerersWorkbench).Register();
			CreateRecipe().AddIngredient<HiveBrooch>().AddIngredient(ItemID.ChlorophyteBar, 14).AddIngredient(ItemID.VialofVenom, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
