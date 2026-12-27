using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MoonlitScimitar : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hold(Player p, ArmState s) {
			if (Every(s, 10f)) {
				Mana(p, 15 + (int)(E(p).mastery / 10f));
				Start(s, 5f);
			}
			if (On(s)) Power(p, 0.15f);
		}
	}
}
