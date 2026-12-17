using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Mirage Matriarch's thrown lance of sand.</summary>
	public class SandLance : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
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
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.Lerp(lightColor, new Color(255, 230, 170), 0.5f), 0.35f, 0.1f);
			return false;
		}
	}

	/// <summary>Lingering puff of sand from Dune Sweep.</summary>
	public class SandPuff : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.rotation += 0.03f;
			Projectile.Opacity = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 0.9f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.timeLeft > 20;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(240, 220, 160), 0.4f) * Projectile.Opacity;
	}

	/// <summary>Homing scarab (ai[1] = target player). Stops homing after a while.</summary>
	public class HomingScarab : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 220;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int t = (int)Projectile.ai[1];
			if (Projectile.ai[0] > 15 && Projectile.ai[0] < 100 && t >= 0 && t < Main.maxPlayers && Main.player[t].active && !Main.player[t].dead) {
				Vector2 desired = (Main.player[t].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.04f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.frame = (int)(Projectile.ai[0] / 4) % 2;
		}
	}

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
