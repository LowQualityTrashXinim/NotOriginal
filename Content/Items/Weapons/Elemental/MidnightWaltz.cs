using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MidnightWaltz : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot)) s.clock[3] = 300;
			else if (shot.kind == Attack.Normal) s.clock[4] = 300;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Normal && s.clock[3] > 0 || Charge(shot) && s.clock[4] > 0) m.SourceDamage += 0.2f;
		}
	}
}
