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
	/// <summary>Ember Lioness's skill: a ring of coals for 12 seconds that softens hits and strikes back at enemies you hit inside.</summary>
	public class EmberSanctum : ArmEntity
	{
		public const float Radius = 10f;
		protected override int Life => 720;
		/// <summary>The jump that moves it was used.</summary>
		public bool moved;
		int rest;

		protected override void Step(Player p, int t) {
			if (t == 1 && Star(2)) Projectile.timeLeft += 360;
			if (rest > 0) rest--;
			Edge(Radius, 4);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (rest > 0 || n.Distance(Projectile.Center) > Radius * 16f) return;
			rest = 150;
			Blast(Radius, Star(2) ? 1.2f : 0.8f, 2f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Inside(p, Radius)) p.endurance += 0.15f;
		}
	}
}
