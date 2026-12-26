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
	/// <summary>A critical hit has a 1 in 3 chance to throw a splinter at another enemy within 20 tiles, dealing 50% of the hit's damage.</summary>
	public class DiamondBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!hit.Crit || !Main.rand.NextBool(3)) return;
			List<NPC> near = Near(target.Center, 20f, target.whoAmI);
			if (near.Count > 0) Fire(p, ProjectileID.DiamondBolt, target.Center, (near[0].Center - target.Center).SafeNormalize(Vector2.UnitX) * 12f, Pct(dmg, 0.5f, 10));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Diamond, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
