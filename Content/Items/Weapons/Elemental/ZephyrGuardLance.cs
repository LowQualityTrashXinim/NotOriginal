using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ZephyrGuardLance : ZephyrGuardArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;
	}
}
