using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FairShare : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Guardian;
		protected override int Speed => 22;

		public override void OnHurt(Player p, ArmState s, Player.HurtInfo info) {
			if (!Every(s, 8f)) return;
			Mana(p, 40);
			p.GetModPlayer<Common.Players.StylePlayer>().Mend(p.statLifeMax2 * 0.04f, 4f);
		}
	}
}
