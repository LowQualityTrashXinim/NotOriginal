using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FreshBough : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 12f);

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (On(s) && Every(s, 0.5f)) Stack(s, 3, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			Power(p, 0.05f * s.count[2]);
			E(p).mastery += 16f * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
