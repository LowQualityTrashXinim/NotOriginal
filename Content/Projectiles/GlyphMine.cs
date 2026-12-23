using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A small mine left by the Mine Glyph: arms after a moment, pops when an enemy touches it or after 3 seconds.</summary>
	public class GlyphMine : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.RubyBolt;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.timeLeft < 165 ? null : false;

		public override void AI() {
			Projectile.velocity *= 0.9f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.15f, 0.1f);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f, Pitch = 0.5f }, Projectile.Center);
			for (int i = 0; i < 12; i++) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.3f);
				d.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.MagicPixel.Value;
			float pulse = 0.6f + 0.4f * (float)System.Math.Sin(Main.GameUpdateCount * 0.25f);
			Vector2 at = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, at, new Rectangle(0, 0, 1, 1), new Color(255, 90, 60, 0) * pulse, MathHelper.PiOver4, new Vector2(0.5f), 9f, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, at, new Rectangle(0, 0, 1, 1), new Color(255, 220, 160, 0), MathHelper.PiOver4, new Vector2(0.5f), 4f, SpriteEffects.None);
			return false;
		}
	}
}
