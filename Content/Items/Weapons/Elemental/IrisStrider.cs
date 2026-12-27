using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class IrisStrider : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			Start(s, 15f);
			p.velocity = new Vector2(-aim.X * 7f, -5f);
			p.fallStart = (int)(p.position.Y / 16f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			p.statDefense += 12;
			p.moveSpeed += 0.15f;
		}
	}
}
