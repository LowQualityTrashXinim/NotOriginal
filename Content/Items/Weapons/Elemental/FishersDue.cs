using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class FishersDue : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += 0.16f + 0.01f * Math.Min(20, p.anglerQuestsFinished);
		}
	}
}
