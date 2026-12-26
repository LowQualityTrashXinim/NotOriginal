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
	/// <summary>Ring of the Hollow Star, made from the Nightmare Ring.</summary>
	public class RingOfTheHollowStar : NightmareRing
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Bolts => 4;
		protected override float Share => 0.7f;
		int rest;

		protected override void Update(Player p) {
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (!hit.Crit || rest > 0) return;
			rest = 60;
			Burst(p, target.Center, 5f, Pct(dmg, 1.2f), W5Style.Void);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<NightmareRing>().AddIngredient(ItemID.FragmentNebula, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
