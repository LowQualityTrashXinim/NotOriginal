using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class GrandSupremeToySword : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hold(Player p, ArmState s) {
			int town = 0;
			foreach (NPC n in Main.ActiveNPCs) if (n.townNPC && !n.homeless) town++;
			Power(p, Math.Min(0.24f, 0.015f * town));
		}
	}
}
