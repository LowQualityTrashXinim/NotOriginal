using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class MilitiaHalberd : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 15;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (shot.kind == Attack.Normal && Every(s, 5f)) Pop(p, n.Center, 2f, shot, 1.6f);
		}
	}
}
