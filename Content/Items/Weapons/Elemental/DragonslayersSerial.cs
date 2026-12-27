using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DragonslayersSerial : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		public override void SwitchedOut(Player p, ArmState s) {
			if (Every(s, 20f)) E(p).Rally(0.24f, 10f);
		}
	}
}
