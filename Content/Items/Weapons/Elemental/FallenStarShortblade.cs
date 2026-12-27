using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FallenStarShortblade : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (s.clock[1] <= 0 && Main.rand.NextBool() && Every(s, 7f)) Drop(p, n, 2f, Look.Cracker, 4f);
		}
	}
}
