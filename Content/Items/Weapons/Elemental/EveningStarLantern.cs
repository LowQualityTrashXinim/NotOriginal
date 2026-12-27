using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class EveningStarLantern : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hold(Player p, ArmState s) {
			if (Every(s, 10f)) Start(s, 7f);
			if (On(s)) Power(p, Math.Min(0.35f, 0.08f + 0.0015f * E(p).mastery));
		}
	}
}
