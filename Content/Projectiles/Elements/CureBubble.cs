using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Bubbling Dosage's skill: bounces from enemy to enemy, healing you with every bounce.</summary>
	public class CureBubble : ArmEntity
	{
		protected override int Life => 600;
		protected override int Size => 34;
		protected override bool Bob => false;
		/// <summary>A big one hits harder and holds ordinary enemies.</summary>
		public bool big;
		int bounces, rest;

		protected override void Step(Player p, int t) {
			if (t == 1) Projectile.scale = big ? 1.5f : 1f;
			if (rest > 0) rest--;
			var near = Near(Projectile.Center, 34f);
			int goal = Star(1) ? 8 : 5;
			if (near.Count == 0 || bounces >= goal) {
				if (bounces > 0 || t > 90) Projectile.Kill();
				return;
			}
			NPC next = near[rest > 0 && near.Count > 1 ? 1 : 0];
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f, 0.09f);
			if (rest > 0 || Projectile.Distance(next.Center) > 24f + Math.Max(next.width, next.height) / 2f) return;
			bounces++;
			rest = 24;
			Projectile.velocity = Main.rand.NextVector2CircularEdge(9f, 9f);
			Blast(3f, big ? 1.1f : 0.8f, 1f);
			if (big && !next.boss) next.GetGlobalNPC<Common.Systems.CardNPC>().root = 120;
			Cure(p, 0.015f);
		}

		void Cure(Player p, float share) {
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			e.Heal(1f + p.statLifeMax2 * share);
			e.State(Tag.arm).clock[6] = 900;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 16; i++) Dust.NewDustPerfect(Projectile.Center, DustID.DungeonWater, Main.rand.NextVector2CircularEdge(4f, 4f)).noGravity = true;
			if (bounces >= 5 && Mine) Cure(Owner, 0.04f);
		}
	}
}
