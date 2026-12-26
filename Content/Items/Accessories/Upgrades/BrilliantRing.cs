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
	/// <summary>Brilliant Ring, made from the Clearcut Ring.</summary>
	public class BrilliantRing : ClearcutRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Crit => 7;
		protected override float CritDamage => 0.12f;
		protected virtual float BeamShare => 0.4f;
		int rest;

		protected override void Update(Player p) {
			base.Update(p);
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!hit.Crit || rest > 0) return;
			List<NPC> near = Near(target.Center, 20f, target.whoAmI);
			if (near.Count == 0) return;
			rest = 18;
			Beam(p, target.Center, near[0].Center, Pct(dmg, BeamShare), W5Style.Light);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ClearcutRing>().AddIngredient(ItemID.CrystalShard, 20).AddIngredient(ItemID.SoulofLight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
