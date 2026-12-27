using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class GarlandedFeathers : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Hold(Player p, ArmState s) {
			if (p.itemAnimation > 0) s.clock[1] = Math.Max(s.clock[1], 30);
			else if (Every(s, 0.5f)) s.count[3] = Math.Min(6, s.count[3] + 1);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			s.count[4] = s.count[3];
			s.clock[4] = 60;
			s.count[3] = 0;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.06f * s.count[4];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 6);
	}
}
