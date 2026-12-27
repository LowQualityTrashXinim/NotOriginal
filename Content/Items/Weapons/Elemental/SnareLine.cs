using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SnareLine : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Ailing(n)) Start(s, 12f);
			if (Charge(shot) && !Boss(n) && Every(s, 4f)) n.GetGlobalNPC<Common.Systems.CardNPC>().root = 60;
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.1f);
			E(p).mastery += 80f;
		}
	}
}
