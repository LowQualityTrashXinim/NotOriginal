using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// A mirror shard. ai[0] == 0: flies straight (used for call-downs). ai[0] == 1: homes after a moment (armor burst).
	/// </summary>
	public class MirrorShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		/// <summary>Spawns 3 shards above the target from mirrored angles, all aimed at it. Only call on the owner's client.</summary>
		public static void CallDown(Terraria.DataStructures.IEntitySource source, NPC target, int damage, int owner, DamageClass damageClass) {
			if (owner != Main.myPlayer) {
				return;
			}
			float[] angles = { -MathHelper.PiOver2 - 0.9f, -MathHelper.PiOver2, -MathHelper.PiOver2 + 0.9f };
			foreach (float a in angles) {
				Vector2 start = target.Center + a.ToRotationVector2() * 420f;
				Vector2 vel = (target.Center - start).SafeNormalize(Vector2.UnitY) * 18f;
				Projectile p = Projectile.NewProjectileDirect(source, start, vel, ModContent.ProjectileType<MirrorShard>(), damage, 2f, owner);
				p.DamageType = damageClass;
			}
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.ai[0] == 1f && Projectile.localAI[0] > 16) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.12f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.Opacity = System.Math.Min(1f, Projectile.localAI[0] / 6f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(3, 3), 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(230, 240, 255, 100), 0.5f, 0.1f);
			return false;
		}
	}
}
