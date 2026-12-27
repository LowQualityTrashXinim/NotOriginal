using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ZephyrGuardCodex : ZephyrGuardArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;
	}
}
