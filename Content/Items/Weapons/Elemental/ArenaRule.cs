using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ArenaRule : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hold(Player p, ArmState s) {
			if (Near(p.Center, 20f).Count < 2) Power(p, 0.24f);
			else {
				Power(p, 0.14f);
				p.statDefense += 12;
			}
		}
	}
}
