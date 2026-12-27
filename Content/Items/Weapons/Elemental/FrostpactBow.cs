using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FrostpactBow : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Sniper;
		protected override int Speed => 28;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 12f);

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) E(p).mastery += 100f;
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (On(s)) m.CritDamage += 0.3f;
		}
	}
}
