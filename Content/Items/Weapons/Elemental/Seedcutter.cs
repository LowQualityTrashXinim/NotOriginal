using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Seedcutter : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (crit && !Charge(shot) && Every(s, 1f)) Stack(s, 3, 30f);
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			int seeds = s.count[2];
			s.count[2] = 0;
			Mana(p, 12 * seeds);
			for (int i = 0; i < seeds; i++) Bolt(p, p.MountedCenter, aim.RotatedBy((i - 1) * 0.4f) * 12f, 0.5f, Attack.Skill, Element.None, Look.Leaf, Fly.Homing);
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 3);
	}
}
