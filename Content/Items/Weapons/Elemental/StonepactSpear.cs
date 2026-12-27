using System;
using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class StonepactSpear : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 15;

		protected override void Hold(Player p, ArmState s) {
			int n = Math.Min(4, Others(p));
			Power(p, 0.06f * n);
			p.GetCritChance(DamageClass.Generic) += 3f * n;
		}
	}
}
