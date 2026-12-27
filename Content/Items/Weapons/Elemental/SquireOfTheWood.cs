using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SquireOfTheWood : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (Every(s, 15f)) Start(s, 12f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (!On(s)) return;
			E(p).mastery += 60f;
			Power(p, 0.08f);
		}

		public override void StanceEnd(Player p, ArmState s) {
			if (Near(p.Center, 40f) is { Count: > 0 } near) Blast(p, near[0].Center, 2f, 1.8f, Attack.Skill, Element.None, 4f);
		}
	}
}
