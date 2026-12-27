using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Cagebreaker : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Every(s, 8f)) return;
			Start(s, 8f);
			Bolt(p, p.MountedCenter, Aim(p) * 14f, 1.8f, Attack.Skill, Element.None, Look.Crescent, Fly.Straight, pierce: -1).Projectile.scale = 2.2f;
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.15f);
		}
	}
}
