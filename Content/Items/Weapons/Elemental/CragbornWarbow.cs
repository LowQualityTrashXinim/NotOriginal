using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CragbornWarbow : CragbornArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;
	}
}
