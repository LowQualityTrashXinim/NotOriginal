using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class VerdigrisOrb : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Soaked(n)) Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.2f);
		}
	}
}
