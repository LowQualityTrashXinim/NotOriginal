using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Palegrip : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 33;

		protected override void Kill(Player p, ArmState s, NPC n) {
			if (Every(s, 1f)) p.Heal(p.statLifeMax2 * 6 / 100);
		}
	}
}
