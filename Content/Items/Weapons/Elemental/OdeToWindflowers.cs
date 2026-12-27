using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class OdeToWindflowers : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			Start(s, 6f);
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.8f) * 8f, 0.25f, Attack.Skill, Element.None, Look.Leaf, Fly.Homing);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.18f);
		}
	}
}
