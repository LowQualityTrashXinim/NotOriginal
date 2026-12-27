using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SpindleLute : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 20f);

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) E(p).mastery += 100f;
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (shot.kind != Attack.Normal || ++s.count[3] < 4) return;
			s.count[3] = 0;
			Pop(p, n.Center, 3f, shot, 0.7f);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 4);
	}
}
