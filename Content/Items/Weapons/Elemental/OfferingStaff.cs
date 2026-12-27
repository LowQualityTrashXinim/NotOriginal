using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class OfferingStaff : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot)) Stack(s, 3, 6f);
		}

		protected override void Hold(Player p, ArmState s) {
			Power(p, 0.08f * s.count[2]);
			p.manaRegenBonus += 15 * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
