using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ArmoredBloom : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 33;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) || Ailing(n)) Start(s, 8f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.12f);
			E(p).mastery += 50f;
		}
	}
}
