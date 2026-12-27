using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FadingAfterglow : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 7f)) s.count[3] = (s.count[3] + 1) % 3;
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.08f + 0.05f * s.count[3]);

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3] + 1, 3);
	}
}
