using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Tidal Hymn bubble: grows while it drifts, then pops into droplets.</summary>
	public class HymnBubble : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Cantor/HostileBubble";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.alpha = 50;
		}

		public override void AI() {
			float t = 1f - Projectile.timeLeft / 60f;
			Projectile.scale = MathHelper.Lerp(0.6f, 1.6f, t);
			Projectile.velocity *= 0.985f;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= Projectile.scale; // bigger bubble, bigger hit
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item54, Projectile.Center);
			for (int i = 0; i < 10; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue);
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 6; i++) {
				Vector2 vel = (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 6f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, ModContent.ProjectileType<WaterDroplet>(),
					(int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) * Projectile.Opacity;
	}
}
