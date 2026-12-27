using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class TaleFromElsewhere : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] > 0 || Main.rand.NextFloat() > 0.15f) return;
			Every(s, 1f);
			Mana(p, 12);
			p.Heal(Math.Max(1, p.statLifeMax2 / 100));
		}
	}
}
