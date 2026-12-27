using System;
using Terraria;
using Terraria.ID;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	public class HeavyheartedWinter : StarArm
	{
		public override Grip Grip => Grip.Tome;
		public override ArmStyle Style => ArmStyle.Volley;
		protected override int Speed => 14;

		protected override void Hit(Player p, ArmState s, NPC n, ElementShot shot, bool crit, int damage) {
			if (Main.rand.NextFloat() < 0.15f) n.AddBuff(BuffID.Frostburn, 240);
		}

		protected override void Hold(Player p, ArmState s) {
			int count = Math.Min(3, Near(p.Center, 30f).FindAll(n => Cold(n) || Shocked(n)).Count);
			Power(p, 0.07f * count);
			E(p).mastery += 20f * count;
		}

		protected override Look Shot => Look.Icicle;
	}
}
