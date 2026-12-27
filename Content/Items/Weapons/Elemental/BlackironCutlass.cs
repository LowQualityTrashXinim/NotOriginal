using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class BlackironCutlass : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.18f);
		}
	}
}
