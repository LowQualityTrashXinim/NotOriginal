using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PlaywrightsSword : PlaywrightArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;
	}
}
