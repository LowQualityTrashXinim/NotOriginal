using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class OrderOfTwoFaces : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Every(s, 6f)) return;
			s.charges ^= 1;
			if (s.charges == 1) p.Heal(p.statLifeMax2 / 25);
			else Pop(p, n.Center, 4f, shot, 2.4f);
		}
	}
}
