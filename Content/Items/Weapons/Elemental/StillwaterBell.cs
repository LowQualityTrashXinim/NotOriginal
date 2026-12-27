using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class StillwaterBell : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 33;

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (!Every(s, 25f)) return;
			E(p).Shield(p.statLifeMax2 / 5, 600);
			Sound(SoundID.Item35, p.Center);
		}

		protected override void Hold(Player p, ArmState s) {
			if (E(p).shield > 0) Power(p, 0.14f);
		}
	}
}
