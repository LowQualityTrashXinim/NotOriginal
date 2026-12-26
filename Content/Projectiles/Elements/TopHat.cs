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
	/// <summary>Sleight of Flame: a hat left by a trick arrow. Goes off after 4 seconds, or when the skill sets it off.</summary>
	public class TopHat : ArmEntity
	{
		protected override int Life => 240;
		/// <summary>Bonus from the life paid for it.</summary>
		public float extra;

		protected override void Step(Player p, int t) {
			if (Main.rand.NextBool(4)) Dust.NewDustPerfect(Projectile.Top + new Vector2(Main.rand.NextFloat(-10f, 10f), 0f), DustID.Torch, new Vector2(0f, -2f)).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			Blast(5.5f, 1.7f + extra, 6f);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(Projectile.Center, Main.rand.NextBool() ? DustID.Torch : DustID.Confetti, Main.rand.NextVector2CircularEdge(6f, 6f), 0, default, 1.3f);
		}
	}
}
