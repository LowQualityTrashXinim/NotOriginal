using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Firefly Jar firefly: wanders, then seeks enemies.</summary>
	public class Firefly : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.ai[0]++;
			NPC target = Projectile.ai[0] > 15 ? TargetingHelper.ClosestTarget(Projectile.Center, 400f) : null;
			if (target != null) {
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.07f);
			}
			else {
				Projectile.velocity = Projectile.velocity.RotatedBy(System.Math.Sin(Projectile.ai[0] * 0.2f + Projectile.whoAmI) * 0.08f);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 5) % 2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.1f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Bramble Blowpipe dart: poisons and sheds two splinters on hit.</summary>
	public class BrambleDart : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 15) {
				Projectile.velocity.Y += 0.1f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 240);
			if (Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 2; i++) {
					Vector2 vel = Projectile.velocity.RotatedBy(i == 0 ? 0.6f : -0.6f) * 0.5f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<Splinter>(), (int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
				}
			}
		}
	}

	/// <summary>Lantern Moth minion: circles you, then dives at enemies.</summary>
	public class LanternMoth : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<LanternMothBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Projectile.ai[0]++;
			NPC target = FindTarget(owner, 600f);
			if (target == null) {
				float a = Projectile.ai[0] * 0.05f + Projectile.minionPos * 1.5f;
				Vector2 idle = owner.Center + new Vector2((float)System.Math.Cos(a) * 70f, -50f + (float)System.Math.Sin(a * 2f) * 20f);
				KeepTidy(owner, idle);
				MoveTowards(idle, 9f, 15f);
			}
			else {
				// Circle the target, swooping through it every second or so.
				bool dive = Projectile.ai[0] % 60 < 18;
				Vector2 spot = dive ? target.Center : target.Center + (Projectile.ai[0] * 0.06f).ToRotationVector2() * 110f;
				MoveTowards(spot, dive ? 13f : 9f, dive ? 6f : 14f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			if (++Projectile.frameCounter >= 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.15f);
		}
	}

	/// <summary>Ember Rapier stab, based on ExampleMod's shortsword projectile. Every 5th hit bursts into embers.</summary>
	public class EmberRapierProjectile : ModProjectile
	{
		private const int FadeIn = 7;
		private const int FadeOut = 4;
		private const int Total = 16;
		private ref float Timer => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.Size = new Vector2(18);
			Projectile.aiStyle = -1;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.ownerHitCheck = true;
			Projectile.extraUpdates = 1;
			Projectile.timeLeft = 360;
			Projectile.hide = true;
		}

		public override void AI() {
			Player player = Main.player[Projectile.owner];
			Timer++;
			if (Timer >= Total) {
				Projectile.Kill();
				return;
			}
			player.heldProj = Projectile.whoAmI;
			Projectile.Opacity = Utils.GetLerpValue(0f, FadeIn, Timer, true) * Utils.GetLerpValue(Total, Total - FadeOut, Timer, true);
			Vector2 center = player.RotatedRelativePoint(player.MountedCenter, reverseRotation: false, addGfxOffY: false);
			Projectile.Center = center + Projectile.velocity * (Timer - 1f);
			Projectile.spriteDirection = (Vector2.Dot(Projectile.velocity, Vector2.UnitX) >= 0f).ToDirectionInt();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * Projectile.spriteDirection;
			DrawOffsetX = -(32 / 2 - Projectile.width / 2);
			DrawOriginOffsetY = -(32 / 2 - Projectile.height / 2);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity * 6f, 10f, ref point);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 180);
			Player owner = Main.player[Projectile.owner];
			var counter = owner.GetModPlayer<Common.Players.WeaponStatePlayer>();
			counter.rapierHits++;
			if (counter.rapierHits >= 5 && Projectile.owner == Main.myPlayer) {
				counter.rapierHits = 0;
				SoundEngine.PlaySound(SoundID.Item20, target.Center);
				for (int i = 0; i < 5; i++) {
					Vector2 vel = new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-7f, -3f));
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<FriendlyEmber>(), (int)(Projectile.damage * 0.5f), 0f, Projectile.owner);
				}
			}
		}
	}

	/// <summary>Blunderbuss molten slug: arcs and sets enemies on fire.</summary>
	public class MoltenSlug : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.12f;
			Projectile.rotation += 0.3f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.05f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire3, 180);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Molten Chime: hangs at the cursor and tolls three ember rings (magic shockwaves).</summary>
	public class ChimeProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.3f) * 0.3f;
			if (Projectile.ai[0] % 30 == 10) {
				SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.5f, Pitch = 0.2f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 2f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.35f, 0.1f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f);
	}

	/// <summary>Cinder Chime Rod sentry: a floating bell that tolls a shockwave when enemies are close.</summary>
	public class CinderChime : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 34;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.05f) * 0.15f;
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 220f);
			if (target != null && Projectile.ai[0] >= 80) {
				Projectile.ai[0] = 0;
				SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 3f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.08f);
		}
	}
}
