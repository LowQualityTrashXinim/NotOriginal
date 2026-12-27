using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MapmakersSea : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.count[4] == n.whoAmI + 1) {
				if (s.count[2] > 0) s.clock[2] = Math.Max(s.clock[2], 240);
				return;
			}
			s.count[4] = n.whoAmI + 1;
			Stack(s, 3, 10f);
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.07f * s.count[2]);

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
