using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Barkbow's converted wooden arrow. Bursts into 3 splinters when it dies.</summary>
	public class SplinterArrow : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenArrowFriendly);
			AIType = ProjectileID.WoodenArrowFriendly;
			Projectile.width = 10;
			Projectile.height = 10;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture);
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Vector2 baseVel = Projectile.oldVelocity.SafeNormalize(Vector2.UnitX) * 6f;
			int side = Projectile.scale > 1.2f ? 3 : 1; // the Barkbow's heavy log arrow bursts into seven
			for (int i = -side; i <= side; i++) {
				Vector2 vel = baseVel.RotatedBy(MathHelper.ToRadians(25 * i / (float)side)) * Main.rand.NextFloat(0.85f, 1.1f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity, vel,
					ModContent.ProjectileType<Splinter>(), (int)(Projectile.damage * 0.4f), 0f, Projectile.owner);
			}
		}
	}
}
