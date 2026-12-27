using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FinalArgument : StarArm
	{
		public override int Stars => 3;
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Crusher;
		protected override int Speed => 34;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 12f);

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (On(s) && Every(s, 2.5f)) Pop(p, n.Center, 4f, shot, 0.8f);
		}
	}
}
