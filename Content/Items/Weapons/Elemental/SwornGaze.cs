using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SwornGaze : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 26;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 10f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			p.manaRegenBonus += 60;
			Power(p, 0.1f);
		}
	}
}
