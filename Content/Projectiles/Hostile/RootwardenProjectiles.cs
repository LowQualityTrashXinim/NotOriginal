using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Seed fired in fans by the Rootwarden.</summary>
	public class RootThorn : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(6)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0, 0, 100, default, 0.7f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
		}
	}

	/// <summary>
	/// A root that erupts out of the ground. It spawns with its base on the ground, shows a warning for
	/// <see cref="Warning"/> ticks, then rises, then sinks back down.
	/// </summary>
	public class RootSpike : ModProjectile
	{
		public const int Warning = 50;
		private const int Rise = 8;
		private const int Hold = 30;
		private const int Sink = 14;
		private ref float Timer => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 112;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Rise + Hold + Sink;
		}

		/// <summary>0 = hidden, 1 = fully out of the ground.</summary>
		private float Extension {
			get {
				float t = Timer - Warning;
				if (t < 0) return 0f;
				if (t < Rise) return t / Rise;
				if (t < Rise + Hold) return 1f;
				return MathHelper.Clamp(1f - (t - Rise - Hold) / Sink, 0f, 1f);
			}
		}

		public override void AI() {
			Timer++;
			if (Timer < Warning) {
				// Warning: dirt and leaves bubbling out of the ground.
				if (Main.rand.NextBool(2)) {
					Vector2 bottom = Projectile.Bottom + new Vector2(Main.rand.NextFloat(-14, 14), -4);
					Dust d = Dust.NewDustPerfect(bottom, Main.rand.NextBool() ? DustID.Dirt : DustID.Grass, new Vector2(0, -Main.rand.NextFloat(1f, 3f)), 0, default, 1.1f);
					d.noGravity = Timer > Warning - 20;
				}
			}
			else if (Timer == Warning) {
				SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Bottom);
			}
		}

		public override bool CanHitPlayer(Player target) => Extension > 0.3f;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			int visible = (int)(Projectile.height * Extension);
			Rectangle hitbox = new Rectangle(projHitbox.X, projHitbox.Bottom - visible, projHitbox.Width, visible);
			return hitbox.Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			float ext = Extension;
			if (ext <= 0f) {
				return false;
			}
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			int visible = (int)(tex.Height * ext);
			Rectangle source = new Rectangle(0, 0, tex.Width, visible); // the tip comes out first
			Vector2 drawPos = Projectile.Bottom - Main.screenPosition;
			Main.EntitySpriteDraw(tex, drawPos, source, lightColor, 0f, new Vector2(tex.Width / 2f, visible), 1f, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Sharp leaf that sways down during Leaf Storm.</summary>
	public class FallingLeaf : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity.X = (float)System.Math.Sin(Projectile.ai[0] * 0.06f + Projectile.ai[1]) * 2.2f;
			Projectile.rotation = Projectile.velocity.X * 0.3f;
			Projectile.frame = Projectile.ai[1] > 3f ? 1 : 0;
			// Only start colliding with tiles once well below the spawn height.
			Projectile.tileCollide = Projectile.ai[0] > 90;
		}
	}
}
