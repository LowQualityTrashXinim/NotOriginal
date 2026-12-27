using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class BackstreetFlash : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hold(Player p, ArmState s) {
			if (s.clock[1] <= 0) Power(p, 0.18f);
		}

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) => s.clock[1] = 300;
	}
}
