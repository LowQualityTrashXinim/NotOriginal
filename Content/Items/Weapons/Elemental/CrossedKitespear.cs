using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class CrossedKitespear : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.12f;
		}

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 6f);

		protected override void Hold(Player p, ArmState s) {
			if (On(s) && s.stance % 60 == 0) Mana(p, 6);
		}
	}
}
