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
	/// <summary>Perfumer's Lamp's skill: burns for 22 seconds, puffing at enemies. Burning enemies nearby make it stronger.</summary>
	public class ScentLamp : ArmEntity
	{
		protected override int Life => 1320;
		/// <summary>Gathered from burning enemies: 2 for the second level, then every 2 more for a great cloud.</summary>
		int scents, gather;
		/// <summary>Ticks of the burst's rain left.</summary>
		public int rain;

		protected override void Step(Player p, int t) {
			if (gather > 0) gather--;
			if (gather <= 0 && Near(Projectile.Center, 18f).Exists(n => ElementNPC.Of(n).burning > 0)) {
				gather = Star(1) ? 75 : 120;
				Gather();
			}
			float strong = Star(1) ? 1.2f : 1f;
			var near = Near(Projectile.Center, 22f);
			if (rain > 0) {
				rain--;
				if (rain % (Star(4) ? 12 : 18) == 0 && near.Count > 0) {
					Vector2 at = Main.rand.Next(near).Center;
					if (Mine) Arms.Beam(Projectile, at - new Vector2(0f, 240f), at, 0.95f, rain % 54 == 0);
					Weaken(near);
				}
				return;
			}
			if (t % 90 != 0 || near.Count == 0) return;
			for (int i = 0; i < (scents >= 2 ? 2 : 1); i++) BlastAt(near[i % near.Count].Center, 3f, 0.75f * strong, 1f);
			Weaken(near);
		}

		public void Gather() {
			scents++;
			if (scents < 4) return;
			scents = 2;
			var near = Near(Projectile.Center, 22f);
			if (near.Count > 0) BlastAt(near[0].Center, 6.5f, 2.8f * (Star(1) ? 1.2f : 1f), 3f);
		}

		void Weaken(System.Collections.Generic.List<NPC> near) {
			if (!Star(2)) return;
			foreach (NPC n in near) {
				ElementNPC k = ElementNPC.Of(n);
				k.weak = Element.Grass;
				k.weakTime = 600;
			}
		}
	}
}
