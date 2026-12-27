using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class Moonfang : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 12f)) Summon<GiftLeaf>(p, n.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		public override void Gift(Player p, ArmState s) => Start(s, 12f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			Power(p, 0.2f);
		}
	}
}
