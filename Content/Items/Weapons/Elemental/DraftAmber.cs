using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DraftAmber : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (Every(s, 18f)) Start(s, 6f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s) || s.stance % 120 != 0) return;
			p.Heal(p.statLifeMax2 / 25);
			Mana(p, 10);
		}
	}
}
