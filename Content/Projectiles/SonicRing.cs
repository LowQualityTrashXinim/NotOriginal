using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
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
}
