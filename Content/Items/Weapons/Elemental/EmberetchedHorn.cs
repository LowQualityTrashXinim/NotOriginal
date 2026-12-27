using System;
using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class EmberetchedHorn : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Duelist;
		protected override int Speed => 20;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Every(s, 12f)) Pop(p, n.Center, 5f, shot, p.statLifeMax2 * 0.6f / Math.Max(1f, shot.power));
		}

		protected override void Extra(Player p, ArmState s, NPC n) => n.AddBuff(BuffID.OnFire3, 240);
	}
}
