using System;
using Microsoft.Xna.Framework;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class PureCurrent : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void AfterCharge(Player p, ArmState s, Vector2 aim) {
			if (E(p).bond <= 0) E(p).AddBond(0.2f);
		}

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (shot.kind == Attack.Normal && E(p).bond > 0) E(p).bond = Math.Max(0, E(p).bond - Math.Max(1, p.statLifeMax2 / 200));
		}

		protected override void Hold(Player p, ArmState s) {
			if (E(p).bond > 0) Power(p, 0.22f);
		}
	}
}
