using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Paradox Lens orb. Flies for a moment, then bursts into 6 mirrored homing shards.</summary>
	public class ParadoxOrb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 36;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			Projectile.rotation += 0.15f;
			Projectile.velocity *= 0.97f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.8f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(10, 10), DustID.GemDiamond, Vector2.Zero, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.6f, Pitch = 0.3f }, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			// Three pairs, each pair mirrored across the orb's travel direction.
			float baseRot = Projectile.oldVelocity.ToRotation();
			float[] offsets = { 0.35f, 1.2f, 2.3f };
			foreach (float off in offsets) {
				for (int side = -1; side <= 1; side += 2) {
					Vector2 vel = (baseRot + off * side).ToRotationVector2() * 9f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
						ModContent.ProjectileType<ParadoxShard>(), (int)(Projectile.damage * 0.55f), Projectile.knockBack * 0.5f, Projectile.owner);
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(240, 245, 255, 150);
	}
}
