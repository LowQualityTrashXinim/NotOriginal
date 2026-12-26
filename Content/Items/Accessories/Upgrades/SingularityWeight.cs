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
	/// <summary>Singularity Weight, made from the Gravity Anchor.</summary>
	public class SingularityWeight : GravityAnchor
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float WeighChance => 0.5f;
		protected override float WeighedBonus => 0.13f;
		protected virtual int CrushEvery => 8;
		int hits;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (++hits < CrushEvery) return;
			hits = 0;
			Burst(p, target.Center, 3f, Pct(dmg, 1.5f), W5Style.Void, 0f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GravityAnchor>().AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.Ectoplasm, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
