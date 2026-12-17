using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Piercing crescent of water from the Tidebreaker and the Tidecaller set bonus.</summary>
	public class WaterWave : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.97f;
			Projectile.Opacity = Projectile.timeLeft < 12 ? Projectile.timeLeft / 12f : 1f;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0, 0, 100, default, 1.1f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.1f, 0.35f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 230, 255, 150), 0.35f, 0.06f);
			return false;
		}
	}

	/// <summary>Siren's Call arrow: pierces and pulses.</summary>
	public class SonicArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 240;
			Projectile.arrow = true;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.15f, 0.4f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 240, 255, 100), 0.45f, 0.08f);
			return false;
		}
	}

	/// <summary>Tidal Hymn bubble: grows while it drifts, then pops into droplets.</summary>
	public class HymnBubble : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HostileBubble";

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

	public class WaterDroplet : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.15f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	/// <summary>Coral Spire sentry. Sits on the ground and fires water bolts.</summary>
	public class CoralSpire : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 44;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 10f);
			Projectile.ai[0]++;
			Player owner = Main.player[Projectile.owner];
			NPC target = null;
			if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC].CanBeChasedBy()
				&& Vector2.Distance(Main.npc[owner.MinionAttackTargetNPC].Center, Projectile.Center) < 800f) {
				target = Main.npc[owner.MinionAttackTargetNPC];
			}
			target ??= TargetingHelper.ClosestTarget(Projectile.Center, 800f, true);
			if (target != null && Projectile.ai[0] >= 40) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					Vector2 from = Projectile.Top + new Vector2(0, 8);
					Vector2 vel = (target.Center - from).SafeNormalize(Vector2.UnitY) * 12f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, vel, ModContent.ProjectileType<SentryWaterBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
				}
				SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.4f }, Projectile.Center);
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.25f, 0.3f);
		}
	}

	public class SentryWaterBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
			ProjectileID.Sets.SentryShot[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 230, 255, 120), 0.4f, 0.1f);
			return false;
		}
	}
}
