using System;
using Terraria;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HushedSong : StarArm
	{
		public override Grip Grip => Grip.Bow;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 18;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (crit && Every(s, 2f)) p.Heal(Math.Max(2, p.statLifeMax2 / 100));
		}

		protected override void LifeMoved(Player p, ArmState s, int change) {
			if (change > 0) Start(s, 8f);
		}

		protected override void Hold(Player p, ArmState s) {
			if (On(s)) Power(p, 0.14f);
		}
	}
}
