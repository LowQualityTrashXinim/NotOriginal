using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ZephyrGuardSword : ZephyrGuardArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;
	}
}
