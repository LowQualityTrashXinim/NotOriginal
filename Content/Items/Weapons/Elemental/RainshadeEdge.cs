using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RainshadeEdge : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[4] > 0) return;
			s.clock[4] = 600;
			s.count[4] = n.whoAmI + 1;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (s.count[4] == n.whoAmI + 1) m.SourceDamage += 0.24f;
		}

		protected override void Kill(Player p, ArmState s, NPC n) {
			if (s.count[4] != n.whoAmI + 1) return;
			s.clock[4] = s.count[4] = 0;
			Mana(p, 30);
		}
	}
}
