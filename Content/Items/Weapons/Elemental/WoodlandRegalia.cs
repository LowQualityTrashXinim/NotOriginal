using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class WoodlandRegalia : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 28;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 12f)) Summon<GiftLeaf>(p, n.Center, Vector2.Zero, 0f, Attack.Skill);
		}

		public override void Gift(Player p, ArmState s) => Start(s, 12f);

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			E(p).mastery += 80f;
			Power(p, 0.12f);
		}
	}
}
