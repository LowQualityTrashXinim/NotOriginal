using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Sound note that weaves along a sine wave and pierces.</summary>
	public class SonicNote : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.ai[0]++;
			// Weave by rotating the velocity back and forth.
			Projectile.velocity = Projectile.velocity.RotatedBy(System.Math.Cos(Projectile.ai[0] * 0.3f) * 0.08f);
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.2f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.25f, 0.5f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
