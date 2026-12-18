using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles.Friendly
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

	public class Splinter : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 6;
			Projectile.height = 6;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.2f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	/// <summary>Seed fired by the Sproutling minion.</summary>
	public class SproutSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation += 0.25f;
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenFairy, 0, 0, 120, default, 0.7f).noGravity = true;
			}
		}
	}
}
