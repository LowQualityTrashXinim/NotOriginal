using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Frostdawn : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot)) s.clock[3] = 600;
			else s.clock[4] = 600;
		}

		protected override void Hold(Player p, ArmState s) {
			if (s.clock[3] > 0) {
				E(p).mastery += 60f;
				Power(p, 0.08f);
			}
			if (s.clock[4] <= 0) return;
			E(p).mastery += 40f;
			Power(p, 0.08f);
		}

		protected override Look Shot => Look.Icicle;
	}
}
