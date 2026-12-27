using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CallOfCalm : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			p.statLifeMax2 += 50;
			Power(p, 0.12f);
		}
	}
}
