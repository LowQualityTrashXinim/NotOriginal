using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class RedwaveCleaver : StarArm
	{
		public override Grip Grip => Grip.Greatsword;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 32;

		protected override void Bonus(Player p, ArmState s, NPC n, ElementShot shot, ref NPC.HitModifiers m) {
			if (Charge(shot)) m.SourceDamage += Math.Min(0.5f, p.statManaMax2 / 8 * 0.01f);
		}
	}
}
