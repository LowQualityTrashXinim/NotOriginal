using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class SandsageDialogues : StarArm
	{
		public override Grip Grip => Grip.Spear;
		public override ArmStyle Style => ArmStyle.Charger;
		protected override int Speed => 22;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (!Charge(shot) || !Every(s, 3f)) return;
			p.Heal(Math.Max(1, p.statLifeMax2 * 3 / 200));
			Mana(p, 12);
		}
	}
}
