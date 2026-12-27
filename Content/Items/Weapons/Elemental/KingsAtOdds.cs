using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class KingsAtOdds : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (Every(s, 12f)) Start(s, 6f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.26f);
			E(p).mastery += 100f;
		}
	}
}
