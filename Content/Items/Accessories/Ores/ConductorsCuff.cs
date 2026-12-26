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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>Every 5th hit arcs to another enemy within 16 tiles for 50% of the hit's damage.</summary>
	public class ConductorsCuff : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Every => 5;
		protected virtual int Arcs => 1;
		protected virtual float ArcShare => 0.5f;
		int hits;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (++hits < Every) return;
			hits = 0;
			Arc(p, target, dmg);
		}

		protected virtual void Arc(Player p, NPC target, int dmg) {
			List<NPC> near = Near(target.Center, 16f, target.whoAmI);
			for (int i = 0; i < Math.Min(Arcs, near.Count); i++) {
				Beam(p, target.Center, near[i].Center, Pct(dmg, ArcShare, 6), W5Style.Electric);
				OnArc(near[i]);
			}
		}

		protected virtual void OnArc(NPC target) { }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
