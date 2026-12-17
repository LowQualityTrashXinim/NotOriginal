using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Twin Refrain's translucent echo bullet. Gently homes after a short delay.</summary>
	public class EchoBullet : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 1;
			Projectile.alpha = 80;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 12) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 350f, true);
				if (target != null) {
					float speed = Projectile.velocity.Length();
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.06f).SafeNormalize(Vector2.UnitX) * speed;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.25f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 170, 255, 60), 0.5f, 0.1f);
			return false;
		}
	}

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

	public class ParadoxShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 14) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 16f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.1f);
				}
			}
			else {
				Projectile.velocity *= 0.94f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.35f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 235, 255, 80), 0.5f, 0.08f);
			return false;
		}
	}

	/// <summary>Mirrorbreaker's thrown blade. Hits call down mirror shards.</summary>
	public class MirrorbreakerBlade : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 45;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Projectile.timeLeft < 10 ? Projectile.timeLeft / 10f : 1f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.75f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			MirrorShard.CallDown(Projectile.GetSource_FromThis(), target, (int)(Projectile.damage * 0.35f), Projectile.owner, DamageClass.Melee);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(235, 240, 255, 120), 0.4f, 0.04f);
			return false;
		}
	}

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
