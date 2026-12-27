using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Chainsnapper : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Hold(Player p, ArmState s) {
			int n = Math.Min(4, Others(p));
			Power(p, 0.05f * n);
			if (n >= 3) E(p).mastery += 30f;
		}
	}
}
