using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DraftRancor : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 0.3f)) Stack(s, 4, 6f);
		}

		protected override void Hold(Player p, ArmState s) {
			Power(p, 0.05f * s.count[2]);
			p.statDefense += 3 * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 4);
	}
}
