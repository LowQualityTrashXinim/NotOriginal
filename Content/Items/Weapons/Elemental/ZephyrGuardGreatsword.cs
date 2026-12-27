using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ZephyrGuardGreatsword : ZephyrGuardArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;
	}
}
