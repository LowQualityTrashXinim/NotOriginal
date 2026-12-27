using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class GamekeepersRecurve : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Kill(Player p, ArmState s, NPC n) {
			s.count[3] = 1;
			if (Every(s, 1f)) p.Heal(p.statLifeMax2 / 25);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => s.count[3] = 0;

		protected override bool FreeCharge(Player p, ArmState s) => s.count[3] > 0;

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[3], 1);
	}
}
