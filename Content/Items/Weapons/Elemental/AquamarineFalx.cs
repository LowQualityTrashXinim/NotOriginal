using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class AquamarineFalx : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void Hold(Player p, ArmState s) {
			if (Every(s, 10f)) Start(s, 7f);
			if (On(s)) Power(p, Math.Min(0.35f, 0.08f + 0.0015f * E(p).mastery));
		}
	}
}
