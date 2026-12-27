using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class LinesEnd : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (!Every(s, 12f)) return;
			s.count[3] = 3;
			Start(s, 15f);
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!On(s) || s.count[3] <= 0) return;
			if (--s.count[3] == 0) s.stance = 0;
			Pop(p, n.Center, 3f, shot, 0.9f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (On(s) ? s.count[3] : 0, 3);
	}
}
