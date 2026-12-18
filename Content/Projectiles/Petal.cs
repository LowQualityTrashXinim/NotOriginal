using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	public class Petal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 12) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f, 0.08f);
				}
			}
			else {
				Projectile.velocity *= 0.93f;
			}
			Projectile.rotation += 0.2f;
		}
	}
}
