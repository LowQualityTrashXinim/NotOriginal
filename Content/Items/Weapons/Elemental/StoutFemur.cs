using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class StoutFemur : StarArm
	{
		public override Grip Grip => Grip.Sword;
		public override ArmStyle Style => ArmStyle.Flurry;
		protected override int Speed => 13;

		protected override void Hold(Player p, ArmState s) {
			if (Math.Abs(p.velocity.X) > 5.5f) Start(s, 2f);
		}

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (shot.kind == Attack.Normal && On(s)) m.SourceDamage += 0.24f;
		}
	}
}
