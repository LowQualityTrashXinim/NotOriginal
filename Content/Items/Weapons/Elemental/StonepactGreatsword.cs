using System;
using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class StonepactGreatsword : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hold(Player p, ArmState s) {
			int n = Math.Min(4, Others(p));
			Power(p, 0.06f * n);
			p.GetCritChance(DamageClass.Generic) += 3f * n;
		}
	}
}
