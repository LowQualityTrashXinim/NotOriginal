using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Encore's homing echo arrow.</summary>
	public class EchoArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 800f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.1f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.35f, 0.25f, 0.55f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(210, 180, 255, 80), 0.5f, 0.08f);
			return false;
		}
	}
}
