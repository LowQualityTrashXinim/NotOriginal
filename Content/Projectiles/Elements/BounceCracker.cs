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
	/// <summary>Popcracker Primer's skill: bounces 3 times, bursting each time, then scatters 6 small crackers.</summary>
	public class BounceCracker : ArmEntity
	{
		protected override int Life => 300;
		protected override int Size => 22;
		protected override bool Bob => false;
		int bounces;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.tileCollide = true;
		}

		protected override void Step(Player p, int t) {
			Projectile.velocity.Y += 0.35f;
			Projectile.rotation += Projectile.velocity.X * 0.06f;
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Projectile.Top, DustID.Torch, new Vector2(0f, -1f)).noGravity = true;
			if (Near(Projectile.Center, 1.8f).Count > 0 && t > 10 && Projectile.velocity.Y > 0f) Bounce();
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
			if (Projectile.velocity.Y != oldVelocity.Y && oldVelocity.Y > 0f) Bounce();
			return false;
		}

		void Bounce() {
			Blast(4.5f, 1.2f, 5f);
			Projectile.velocity = new Vector2(Projectile.velocity.X * 0.8f, -7.5f);
			if (++bounces >= 3) Projectile.Kill();
		}

		public override void OnKill(int timeLeft) {
			if (!Mine) return;
			for (int i = 0; i < 6; i++) {
				Projectile m = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2((i - 2.5f) * 1.8f, -4f - i % 2 * 2f), ModContent.ProjectileType<CrackerMine>(), 0, 0f, Projectile.owner);
				m.DamageType = Projectile.DamageType;
			}
		}
	}
}
