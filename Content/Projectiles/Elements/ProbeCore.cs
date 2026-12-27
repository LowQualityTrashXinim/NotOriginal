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
	/// <summary>Gradient Theorem's skill: a core for 15 seconds. Calm, it raises your Mastery; overloaded, it lets you set off its beacons.</summary>
	public class ProbeCore : ArmEntity
	{
		protected override int Life => 900;
		public bool over;

		protected override void Step(Player p, int t) {
			Projectile.rotation += over ? 0.15f : 0.03f;
			var near = Near(Projectile.Center, 14f);
			if (t % 120 == 0 && near.Count > 0) Beacon(1);
			if (t % 90 == 0) Blast(6f, over || !Star(6) ? 0.45f : 0.7f, 0f);
			if (Star(2) && t % 60 == 0) foreach (NPC n in near) Weaken(n, ElementNPC.Of(n).aura == Element.Ice ? Element.Ice : Element.Lightning, 90);
		}

		public void Beacon(int n) {
			ArmState s = Arm;
			s.stacks = Math.Min(Star(1) ? 5 : 3, s.stacks + n);
			s.count[3] = Math.Min(4, s.count[3] + n);
			s.clock[3] = 900;
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!over) e.mastery += 30f * Arm.stacks;
			if (Star(2)) e.mastery += 60f;
		}
	}
}
