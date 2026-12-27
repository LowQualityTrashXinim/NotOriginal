using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ForgefireInsight : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Soaked(n) && !Shocked(n) || !Every(s, 12f)) return;
			Start(s, 12f);
			Mana(p, 24);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.14f);
			E(p).mastery += 100f;
		}
	}
}
