using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SootredCleaver : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Hot(n) || Shocked(n)) m.SourceDamage += 0.2f;
		}
	}
}
