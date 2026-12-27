using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DrinkingSong : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hold(Player p, ArmState s) {
			if (!p.HasBuff(BuffID.Tipsy) && !p.HasBuff(BuffID.PotionSickness)) return;
			Power(p, 0.2f);
			p.moveSpeed += 0.15f;
		}
	}
}
