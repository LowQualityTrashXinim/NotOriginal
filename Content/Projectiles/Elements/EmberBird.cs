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
	/// <summary>Dawnwing's burst: a great firebird that flies ahead, burning everything it passes, and bursts at the end.</summary>
	public class EmberBird : ArmEntity
	{
		protected override int Life => 75;
		protected override bool Contact => true;
		protected override int Size => 96;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.velocity.X >= 0f ? 0f : MathHelper.Pi);
			Projectile.scale = 1f + 0.06f * (float)Math.Sin(t * 0.5f);
			for (int i = 0; i < 4; i++) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(50f, 34f), DustID.Torch, -Projectile.velocity * 0.2f, 0, default, 2f).noGravity = true;
		}

		public override void OnKill(int timeLeft) => Blast(9f, 2.2f, 9f);
	}
}
