using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Shockwave that runs along the ground. ai[0] = colour. Moves horizontally at velocity.X and hugs the floor.</summary>
	public class HWave : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = 0f;
			bool walled = WalledShot.Is(Projectile);
			Vector2 before = Projectile.Center - Projectile.velocity;
			// The search starts 10 tiles above the point it's given; a wave that stops at walls only looks 2 tiles up.
			if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Bottom.Y - 8f + (walled ? 128f : 0f), out float ground)) {
				Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
			}
			if (walled && !Collision.CanHitLine(before - new Vector2(0f, 14f), 1, 1, Projectile.Center - new Vector2(0f, 14f), 1, 1)) {
				Projectile.Kill();
				return;
			}
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Dirt, 0, -3f).noGravity = false;
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 15f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Color c = HColor.Of(Projectile.ai[0]);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, c, 0.6f) * Projectile.Opacity, 0f, tex.Size() / 2f, 1f,
				Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}
}
