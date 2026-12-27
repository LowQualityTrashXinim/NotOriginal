using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PulleyBow : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 0.3f)) Stack(s, 6, 5f);
		}

		protected override void Hold(Player p, ArmState s) => Power(p, 0.03f * s.count[2]);

		protected override float Pace(Player p, ArmState s) => 1f + 0.03f * s.count[2];

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 6);
	}
}
