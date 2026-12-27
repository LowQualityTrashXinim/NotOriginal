using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class DraftStarglitter : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Stack(s, 2, 12f);

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Plain(shot)) m.SourceDamage += 0.1f * s.count[2];
		}

		public override (int now, int max) Gauge(Player p, ArmState s) => (s.count[2], 2);
	}
}
