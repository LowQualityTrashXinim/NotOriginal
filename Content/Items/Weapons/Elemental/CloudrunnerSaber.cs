using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CloudrunnerSaber : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 12f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.12f);
			p.moveSpeed += 0.2f;
		}
	}
}
