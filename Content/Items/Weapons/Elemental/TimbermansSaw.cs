using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class TimbermansSaw : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 32;

		protected override void LifeMoved(Player p, ArmState s, int change) {
			if (Every(s, 1f)) Stack(s, 3, 30f);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (s.count[2] == 0) return;
			s.count[3] = s.count[2];
			s.clock[3] = 600;
			Mana(p, 8 * s.count[2]);
			s.count[2] = 0;
			Start(s, 10f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) {
				Power(p, 0.07f * s.count[3]);
				E(p).mastery += 25f * s.count[3];
			}
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
