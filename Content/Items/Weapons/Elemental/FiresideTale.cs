using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FiresideTale : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 10f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.18f);
			p.moveSpeed += 0.15f;
		}
	}
}
