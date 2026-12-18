using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Coloured prism bolt. ai[0] == 1: slows down and lingers. ai[1] = colour (0 red, 1 green, 2 blue).</summary>
	public class PrismBolt : ModProjectile
	{
		public static Color ColorOf(float index) => (int)index switch {
			0 => new Color(255, 110, 120),
			1 => new Color(120, 255, 150),
			_ => new Color(120, 170, 255),
		};

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
		}

		public override void AI() {
			if (Projectile.ai[0] == 1f) {
				Projectile.velocity *= 0.95f;
			}
			Projectile.rotation += 0.15f;
			Color c = ColorOf(Projectile.ai[1]);
			Lighting.AddLight(Projectile.Center, c.ToVector3() * 0.5f);
			if (Projectile.timeLeft < 20) {
				Projectile.Opacity = Projectile.timeLeft / 20f;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = ColorOf(Projectile.ai[1]);
			c.A = 120;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.4f, 0.1f);
			return false;
		}
	}
}
