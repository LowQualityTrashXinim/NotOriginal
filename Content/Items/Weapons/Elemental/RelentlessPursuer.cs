using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RelentlessPursuer : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.count[4] != n.whoAmI + 1) s.count[3] = 0;
			s.count[4] = n.whoAmI + 1;
			if (Every(s, 0.2f)) s.count[3] = Math.Min(5, s.count[3] + 1);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (s.count[4] == n.whoAmI + 1) m.SourceDamage += 0.05f * s.count[3];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 5);
	}
}
