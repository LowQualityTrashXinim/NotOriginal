using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CouriersBow : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Charge(shot) && WeakSpot(p, n) && Every(s, 6f)) Pop(p, n.Center, 1.5f, shot, 1f);
		}
	}
}
