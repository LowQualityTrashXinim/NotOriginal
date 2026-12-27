using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ZephyrGuardWarbow : ZephyrGuardArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;
	}
}
