using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Resonance Tome bolt. ai[0] == 0: main bolt that splits into 2 echoes on hit. ai[0] == 1: homing echo.</summary>
	public class ResonantBolt : ModProjectile
	{
		private bool IsEcho => Projectile.ai[0] == 1f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			if (IsEcho) {
				Projectile.scale = 0.7f;
				Projectile.localAI[0]++;
				if (Projectile.localAI[0] > 10) {
					NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
					if (target != null) {
						Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f;
						Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
					}
				}
			}
			Projectile.rotation += 0.2f;
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard, -Projectile.velocity * 0.2f, 100, default, 0.9f);
				d.noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.4f, 0.25f, 0.6f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (IsEcho || Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 2; i++) {
				Vector2 vel = Projectile.velocity.RotatedBy(MathHelper.ToRadians(i == 0 ? 120 : -120)) * 0.8f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel, Type, (int)(Projectile.damage * 0.5f), 0f, Projectile.owner, 1f);
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.PurpleCrystalShard, Main.rand.NextVector2Circular(3, 3), 100, default, 1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(230, 200, 255, 100);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 180, 255, 60), 0.45f, 0.08f);
			return false;
		}
	}
}
