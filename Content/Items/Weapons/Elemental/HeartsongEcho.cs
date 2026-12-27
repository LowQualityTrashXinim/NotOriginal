using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HeartsongEcho : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 12f);
			if (!Main.rand.NextBool(5)) return;
			Later(p, 30, () => { if (n.active) Pop(p, n.Center, 2f, shot, 0.8f); });
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) E(p).mastery += 70f;
		}
	}
}
