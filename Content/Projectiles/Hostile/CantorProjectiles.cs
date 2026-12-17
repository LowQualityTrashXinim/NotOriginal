using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Expanding ring of sound. Only the ring's edge hurts, so you can be inside or outside it safely.</summary>
	public class SonicRing : ModProjectile
	{
		private const float GrowSpeed = 5.5f;
		private const float MaxRadius = 1100f;
		private const float Thickness = 16f;
		private float Radius => Projectile.ai[0] * GrowSpeed + 30f;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = (int)(MaxRadius / GrowSpeed);
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity = Vector2.Zero;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			// Distance from the ring centre to the closest and farthest points of the target's hitbox.
			Vector2 c = Projectile.Center;
			float closestX = MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right);
			float closestY = MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom);
			float near = Vector2.Distance(c, new Vector2(closestX, closestY));
			float farX = System.Math.Max(System.Math.Abs(c.X - targetHitbox.Left), System.Math.Abs(c.X - targetHitbox.Right));
			float farY = System.Math.Max(System.Math.Abs(c.Y - targetHitbox.Top), System.Math.Abs(c.Y - targetHitbox.Bottom));
			float far = new Vector2(farX, farY).Length();
			return near <= Radius + Thickness / 2 && far >= Radius - Thickness / 2;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float scale = Radius * 2f / tex.Width;
			float fade = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 1f;
			// ai[1] == 1: Cinderbell's ember-coloured toll; otherwise the Cantor's cyan.
			Color color = Projectile.ai[1] == 1f ? new Color(255, 150, 60, 0) : new Color(120, 230, 255, 0);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color * 0.8f * fade, 0f, tex.Size() / 2f, scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Water lance: a column of rising bubbles warns for <see cref="Warning"/> ticks, then it shoots straight up.</summary>
	public class WaterLance : ModProjectile
	{
		public const int Warning = 50;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + 90;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < Warning) {
				Projectile.velocity = Vector2.Zero;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Vector2 pos = Projectile.Center + new Vector2(Main.rand.NextFloat(-6, 6), -Main.rand.NextFloat(0, 900));
					Dust d = Dust.NewDustPerfect(pos, DustID.BubbleBurst_Blue, new Vector2(0, -2f), 100, default, 1.1f);
					d.noGravity = true;
				}
			}
			else if (Projectile.ai[0] == Warning) {
				Projectile.velocity = new Vector2(0, -24f);
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.5f }, Projectile.Center);
			}
			Projectile.rotation = 0f;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= Warning;

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[0] < Warning) {
				return false;
			}
			Common.Utilities.DrawHelper.DrawTrailAndSelf(Projectile, new Color(150, 220, 255, 120), 0.5f, 0.05f);
			return false;
		}
	}

	/// <summary>Bubble. ai[0] == 0: lingers and slowly rises. ai[0] == 1: flies with its velocity.</summary>
	public class HostileBubble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
			Projectile.alpha = 60;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity *= 0.95f;
				Projectile.velocity.Y -= 0.03f;
			}
			Projectile.scale = 0.9f + (float)System.Math.Sin(Projectile.timeLeft * 0.2f) * 0.06f;
			if (Projectile.timeLeft < 20) {
				Projectile.alpha += 10;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) * Projectile.Opacity;
	}
}
