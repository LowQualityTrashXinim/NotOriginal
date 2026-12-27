using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class EarlyRiser : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hold(Player p, ArmState s) {
			if (p.statLife >= p.statLifeMax2 * 0.9f) p.GetCritChance(DamageClass.Generic) += 16f;
		}
	}
}
