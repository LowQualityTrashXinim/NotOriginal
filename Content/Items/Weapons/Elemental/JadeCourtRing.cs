using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class JadeCourtRing : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) => Start(s, 10f);

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Normal && On(s)) m.SourceDamage += Math.Min(0.3f, p.statLifeMax2 / 20 * 0.01f);
		}
	}
}
