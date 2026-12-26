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
	/// <summary>Bloodsworn Ring, made from the Heartgem Ring.</summary>
	public class BloodswornRing : HeartgemRing
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected virtual float BurstShare => 1.5f;
		int drunk;

		protected override void Drink(Player p, NPC.HitInfo hit, int life) {
			base.Drink(p, hit, life);
			drunk += life;
			if (drunk < 30) return;
			drunk = 0;
			Burst(p, p.Center, 10f, Pct(Weapon(p), BurstShare), W5Style.Petal, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HeartgemRing>().AddIngredient(ItemID.Ectoplasm, 10).AddIngredient(ItemID.SoulofFright, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
