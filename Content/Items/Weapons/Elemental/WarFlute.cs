using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WarFlute : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 15f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			p.statDefense += 14;
			Power(p, 0.1f);
		}
	}
}
