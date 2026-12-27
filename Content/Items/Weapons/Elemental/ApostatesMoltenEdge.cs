using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ApostatesMoltenEdge : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			Start(s, 12f);
			s.count[3] = 0;
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			s.count[3] = Math.Min(1664, s.count[3] + (int)p.velocity.Length());
			Power(p, 0.02f * (s.count[3] / 128));
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (On(s) ? s.count[3] / 128 : 0, 13);
	}
}
