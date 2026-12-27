using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Unstrung : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.24f;
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Bolt(p, p.MountedCenter + aim * 20f, aim * 20f, 2.2f, Attack.Charged, Element.None, Look.Arrow, Fly.Straight, pierce: 5, strong: true);
	}
}
