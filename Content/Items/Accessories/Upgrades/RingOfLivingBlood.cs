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
	/// <summary>Ring of Living Blood, made from the Bloodsworn Ring.</summary>
	public class RingOfLivingBlood : BloodswornRing
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Healed => 3;
		protected override float BurstShare => 2.2f;

		public override void Late(Player p) {
			if (p.statLife > p.statLifeMax2 * 0.9f) p.GetDamage(DamageClass.Generic) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloodswornRing>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
