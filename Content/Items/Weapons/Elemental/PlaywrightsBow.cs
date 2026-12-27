using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PlaywrightsBow : PlaywrightArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;
	}
}
