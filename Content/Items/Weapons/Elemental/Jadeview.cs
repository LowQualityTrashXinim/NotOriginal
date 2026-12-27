using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Jadeview : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Hold(Player p, ArmState s) {
			int count = 0;
			for (int i = 0; i < 10 && count < 3; i++) {
				if (p.inventory[i].ModItem is not ElementalArm a || a.Type == Type) continue;
				count++;
				if (a.Element != Element.None) E(p).mastery += 35f;
				else Power(p, 0.08f);
			}
		}
	}
}
