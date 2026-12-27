using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Silverglint : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Stack(s, 2, 12f);

		protected override void Hold(Player p, ArmState s) {
			E(p).mastery += 40f * s.count[2];
			Power(p, 0.07f * s.count[2]);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 2);
	}
}
