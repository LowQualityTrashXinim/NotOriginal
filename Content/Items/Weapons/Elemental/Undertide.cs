using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Undertide : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) && Every(s, 3f)) p.Heal(p.statLifeMax2 / 50);
		}

		protected override void LifeMoved(Player p, ArmState s, int change) {
			if (change > 0) Start(s, 8f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.18f);
		}
	}
}
