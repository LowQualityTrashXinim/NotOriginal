using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RipeningFruit : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) || !Every(s, 0.5f)) return;
			Stack(s, 5, 20f);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			s.count[3] = s.count[2];
			s.clock[3] = 40;
			s.count[2] = 0;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.25f * s.count[3];
		}

		protected override void Hold(Player p, ArmState s) {
			E(p).mastery += 16f * s.count[2];
			Power(p, -0.02f * s.count[2]);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 5);
	}
}
