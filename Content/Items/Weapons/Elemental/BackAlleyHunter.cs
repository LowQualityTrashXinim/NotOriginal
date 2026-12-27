using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class BackAlleyHunter : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Draw(Player p, ArmState s, float away) {
			s.count[3] = (int)Math.Min(24f, Math.Max(s.count[3], away * 2f));
			s.clock[1] = 240;
		}

		protected override void Hold(Player p, ArmState s) {
			if (s.count[3] > 0 && Every(s, 1f)) s.count[3] = Math.Max(0, s.count[3] - 4);
			Power(p, 0.01f * s.count[3]);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 24);
	}
}
