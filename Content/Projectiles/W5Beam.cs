using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Effects;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A beam from Center to Center + velocity. ai[0] = <see cref="W5Style"/>, ai[1] = lifetime. Hits each enemy on the line once.</summary>
	public class W5Beam : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		private W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				if (Projectile.ai[1] > 0) {
					Projectile.timeLeft = (int)Projectile.ai[1];
				}
				Vector2 end = Projectile.Center + Projectile.velocity;
				Fx.Ray(Projectile.Center, end, W5.ColorOf(Style), Palette.Of(Style));
				int dust = W5.DustOf(Style);
				int steps = (int)(Projectile.velocity.Length() / 12f);
				for (int i = 0; i <= steps; i++) {
					Dust d = Dust.NewDustPerfect(Vector2.Lerp(Projectile.Center, end, i / (float)Math.Max(1, steps)), dust, Main.rand.NextVector2Circular(1f, 1f), 100, default, 1.1f);
					d.noGravity = true;
				}
			}
			Projectile.localAI[1]++;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.localAI[1] > 4) {
				return false; // only the first four ticks deal damage; the rest is the fading line (counted in AI, once per tick)
			}
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity, 14f, ref _);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) {
			float life = Projectile.ai[1] > 0 ? Projectile.ai[1] : 12f;
			float t = Projectile.timeLeft / life;
			Color c = W5.ColorOf(Style);
			c.A = 0;
			// Soft light around it, then the beam and its core.
			W5.DrawLine(Projectile.Center, Projectile.Center + Projectile.velocity, c * (0.25f * t * Fx.Strength), 30f * t);
			W5.DrawLine(Projectile.Center, Projectile.Center + Projectile.velocity, c * t, 10f * t + 2f);
			W5.DrawLine(Projectile.Center, Projectile.Center + Projectile.velocity, new Color(255, 255, 255, 0) * t, 3f * t + 1f);
			return false;
		}
	}
}
