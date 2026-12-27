using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Fjordsong : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hold(Player p, ArmState s) {
			int bits = 0;
			for (int i = 0; i < 10; i++) if (p.inventory[i].ModItem is ElementalArm a && a.Element != Element.None) bits |= 1 << (int)a.Element;
			int count = Math.Min(4, System.Numerics.BitOperations.PopCount((uint)bits));
			E(p).mastery += 30f * count;
			Power(p, 0.05f * count);
		}
	}
}
