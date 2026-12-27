using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DraftCrescent : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) && WeakSpot(p, n)) Start(s, 10f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.28f);
			p.moveSpeed += 0.15f;
		}
	}
}
