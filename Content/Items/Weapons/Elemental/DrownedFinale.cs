using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DrownedFinale : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (E(p).bond > 0) return;
			E(p).AddBond(0.12f);
			s.count[3] = 1;
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.count[3] == 0) return;
			if (!Charge(shot)) E(p).bond = Math.Max(0, E(p).bond - Math.Max(1, p.statLifeMax2 * 3 / 200));
			if (E(p).bond > 0) return;
			s.count[3] = 0;
			Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.22f);
		}
	}
}
