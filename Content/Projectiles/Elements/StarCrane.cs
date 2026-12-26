using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Cloudcrane Fan's burst: a paper crane that follows for 16 seconds. It joins your next 8 plunges and heals you.</summary>
	public class StarCrane : ArmEntity
	{
		protected override int Life => 960;
		int left = 8;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(-p.direction * 50f, -46f), 0.1f);
			Projectile.spriteDirection = p.direction;
			if (t % 120 == 0) p.GetModPlayer<ElementPlayer>().Heal(p.statLifeMax2 * 0.015f);
		}

		public override void Landed(Player p) {
			if (left <= 0 || !Mine) return;
			left--;
			Arms.Blast(p, p.Bottom, 9f, Tag, Star(2) ? 2.6f : 1.8f, Element.Wind, Attack.Plunge, 4f);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(p.Bottom, DustID.GreenFairy, new Vector2(Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-4f, 0f))).noGravity = true;
		}
	}
}
