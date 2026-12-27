using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Penance : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Ailing(n)) return;
			Start(s, 12f);
			if (crit) s.clock[3] = 720;
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) E(p).mastery += 70f;
			if (s.clock[3] > 0) Power(p, 0.18f);
		}
	}
}
