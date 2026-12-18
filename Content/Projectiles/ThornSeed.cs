using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Thornlash's thrown seed. Arcs with gravity.</summary>
	public class ThornSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 12) {
				Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 12f);
			}
			Projectile.rotation += 0.3f * Projectile.direction;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		private bool hitNPC;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => hitNPC = true;

		public override void OnKill(int timeLeft) {
			if (!hitNPC && timeLeft > 0 && Projectile.owner == Main.myPlayer) {
				Projectile root = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity.SafeNormalize(Vector2.Zero) * 4f, Vector2.Zero,
					ModContent.ProjectileType<DelayedBurst>(), Projectile.damage, 2f, Projectile.owner, 40, 48f, (int)W5Style.Leaf);
				root.DamageType = DamageClass.Melee;
			}
			SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.5f }, Projectile.position);
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
		}
	}
}
