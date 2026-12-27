using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FilletingKnife : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] <= 0 && Main.rand.NextBool() && Every(s, 8f)) Pop(p, n.Center, 1.5f, shot, 2.4f);
		}
	}
}
