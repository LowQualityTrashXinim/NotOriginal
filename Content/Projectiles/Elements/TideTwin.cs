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
	/// <summary>Tidereader's Almanac's skill: a reflection that splashes enemies for 5 seconds, then bursts.</summary>
	public class TideTwin : ArmEntity
	{
		protected override int Life => 300;

		protected override void Step(Player p, int t) {
			Projectile.velocity *= 0.9f;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 22f), DustID.DungeonWater, new Vector2(0f, 1f)).noGravity = true;
			if (t % 45 == 0) Blast(7f, 0.45f, 1f);
		}

		public override void OnKill(int timeLeft) => Blast(8f, 1.6f, 6f);
	}
}
