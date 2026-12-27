using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class ForkedSlingshot : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Barrage;
		protected override int Speed => 10;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) => m.SourceDamage += p.Distance(n.Center) < 256f ? 0.3f : -0.1f;
	}
}
