using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Shared tint for Archivist projectiles: ai[2] == 1 marks a replayed "echo" and draws it purple.</summary>
	public abstract class ArchivistProjectile : ModProjectile
	{
		protected bool IsEcho => Projectile.ai[2] == 1f;
		protected Color Tint(Color normal) => IsEcho ? new Color(200, 140, 255, 160) : normal;
	}

	/// <summary>A fast, straight page.</summary>
	public class FlyingPage : ArchivistProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			Common.Utilities.DrawHelper.DrawTrailAndSelf(Projectile, Tint(Color.Lerp(lightColor, Color.White, 0.5f)), 0.35f, 0.08f);
			return false;
		}
	}

	/// <summary>Glyph from Rewrite: drifts out slowly, then accelerates.</summary>
	public class InkGlyph : ArchivistProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] > 30 && Projectile.velocity.Length() < 12f) {
				Projectile.velocity *= 1.05f;
			}
			Projectile.rotation += 0.08f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.2f, 0.4f);
		}

		public override Color? GetAlpha(Color lightColor) => Tint(Color.White);
	}

	/// <summary>
	/// A straight line across the screen. ai[0] = angle. Shows a thin warning for <see cref="Warning"/> ticks, then becomes an ink beam.
	/// </summary>
	public class InkLine : ArchivistProjectile
	{
		public const int Warning = 55;
		private const int Active = 24;
		private const float HalfLength = 1400f;
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override void AI() {
			Timer++;
			Projectile.velocity = Vector2.Zero;
			if (Timer == Warning) {
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.6f }, Projectile.Center);
			}
		}

		private (Vector2 start, Vector2 end) Ends() {
			Vector2 dir = Projectile.ai[0].ToRotationVector2();
			return (Projectile.Center - dir * HalfLength, Projectile.Center + dir * HalfLength);
		}

		public override bool CanHitPlayer(Player target) => Timer >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			var (start, end) = Ends();
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), start, end, 22f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			bool active = Timer >= Warning;
			float width = active ? 22f : 3f;
			float alpha = active ? 1f - (Timer - Warning) / Active * 0.5f : 0.25f + 0.25f * (Timer / Warning);
			Color color = active ? Tint(new Color(60, 30, 90)) : Tint(new Color(170, 120, 255, 0));
			Vector2 scale = new Vector2(HalfLength * 2f / tex.Width, width / tex.Height);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color * alpha, Projectile.ai[0], tex.Size() / 2f, scale, SpriteEffects.None, 0);
			if (active) {
				// bright core
				Vector2 core = new Vector2(scale.X, scale.Y * 0.3f);
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(220, 180, 255, 0) * alpha, Projectile.ai[0], tex.Size() / 2f, core, SpriteEffects.None, 0);
			}
			return false;
		}
	}
}
