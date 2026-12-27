using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WayfarersSidearm : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] > 0 || ++s.count[3] < 5) return;
			s.count[3] = 0;
			Every(s, 1.5f);
			p.Heal(Math.Max(1, p.statLifeMax2 * 3 / 200));
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 5);
	}
}
