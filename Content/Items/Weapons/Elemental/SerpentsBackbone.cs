using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SerpentsBackbone : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void Hold(Player p, ArmState s) {
			if (Every(s, 4f)) s.count[3] = Math.Min(5, s.count[3] + 1);
			Power(p, 0.06f * s.count[3]);
			p.endurance -= 0.03f * s.count[3];
		}

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) => s.count[3] = Math.Max(0, s.count[3] - 1);
		public override void SwitchedOut(Player p, ArmState s) => s.count[3] = 0;

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 5);
	}
}
