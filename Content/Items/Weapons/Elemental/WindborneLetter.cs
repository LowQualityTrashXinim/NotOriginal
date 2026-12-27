using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WindborneLetter : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 10f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.12f);
			E(p).mastery += 50f;
		}
	}
}
