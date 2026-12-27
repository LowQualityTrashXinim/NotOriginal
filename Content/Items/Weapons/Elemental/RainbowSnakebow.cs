using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RainbowSnakebow : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Draw(Player p, ArmState s, float away) {
			if (E(p).from > 0 && Every(s, 10f)) Start(s, 8f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.28f);
		}
	}
}
