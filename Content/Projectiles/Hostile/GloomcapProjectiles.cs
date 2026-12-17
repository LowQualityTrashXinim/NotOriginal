using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Slow, lingering spore cloud. Drifts down and sways.</summary>
	public class SporeCloud : ModProjectile
	{
		private const int Life = 220;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Life;
			Projectile.alpha = 255;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity.X = (float)System.Math.Sin(Projectile.ai[0] * 0.04f + Projectile.whoAmI) * 0.6f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.01f, 1.1f);
			// Fade in, then fade out at the end.
			if (Projectile.ai[0] < 20) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 60, Projectile.ai[0] / 20f);
			}
			else if (Projectile.timeLeft < 30) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 60, Projectile.timeLeft / 30f);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 8) % 3;
			Projectile.rotation += 0.01f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.alpha < 140;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(140, 190, 255), 0.6f) * Projectile.Opacity;
	}

	/// <summary>Small spore. ai[0] == 0: falls with gravity. ai[0] == 1: flies straight.</summary>
	public class SporeBullet : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.18f, 10f);
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
			if (Main.rand.NextBool(8)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>Bolt that homes on player ai[1] for a short while.</summary>
	public class MyceliumBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 200;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int t = (int)Projectile.ai[1];
			if (Projectile.ai[0] < 70 && t >= 0 && t < Main.maxPlayers && Main.player[t].active && !Main.player[t].dead) {
				Vector2 desired = (Main.player[t].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 6.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.035f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.45f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Common.Utilities.DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 210, 255, 80), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Planted mushroom that pulses, then bursts into 8 spores.</summary>
	public class SporeMine : ModProjectile
	{
		public const int Fuse = 75;

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Fuse;
		}

		public override bool CanHitPlayer(Player target) => false;

		public override void AI() {
			Projectile.velocity *= 0.9f;
			float t = 1f - Projectile.timeLeft / (float)Fuse;
			Projectile.scale = 1f + (float)System.Math.Sin(t * t * 40f) * 0.12f * t;
			Lighting.AddLight(Projectile.Center, 0.1f * t, 0.25f * t, 0.6f * t);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			for (int i = 0; i < 15; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 0, default, 1.3f).velocity *= 2f;
			}
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			for (int i = 0; i < 8; i++) {
				Vector2 vel = (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 4.5f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ModContent.ProjectileType<SporeBullet>(), Projectile.damage, 0f, Main.myPlayer, 1f);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}
