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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>Every 6th hit fires an amethyst bolt at the enemy, dealing 60% of the hit's damage.</summary>
	public class AmethystRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Every => 6;
		protected virtual int Bolts => 1;
		protected virtual float Share => 0.6f;
		int hits;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (++hits < Every) return;
			hits = 0;
			for (int i = 0; i < Bolts; i++) Shoot(p, target, Pct(dmg, Share, 8), (i - (Bolts - 1) / 2f) * 0.22f);
		}

		protected virtual void Shoot(Player p, NPC target, int dmg, float off) =>
			Fire(p, ProjectileID.AmethystBolt, p.Center, (target.Center - p.Center).SafeNormalize(Vector2.UnitX).RotatedBy(off) * 10f, dmg);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.CopperBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.TinBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
