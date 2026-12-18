using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Thornpike's thrust. Same movement as ExampleMod's spear.</summary>
	public class ThornpikeProjectile : ModProjectile
	{
		private const float HoldoutRangeMin = 24f;
		private const float HoldoutRangeMax = 84f;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			player.heldProj = Projectile.whoAmI;
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * HoldoutRangeMin, Projectile.velocity * HoldoutRangeMax, progress);
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			if (!Main.dedServ && Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass, 0, 0, 100, default, 0.8f).noGravity = true;
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 180);
		}

		/// <summary>Tipper: hits near the full reach of the thrust deal 50% more.</summary>
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			Player player = Main.player[Projectile.owner];
			if (Vector2.Distance(player.MountedCenter, target.Hitbox.ClosestPointInRect(player.MountedCenter)) > 60f) {
				modifiers.SourceDamage *= 1.5f;
				for (int i = 0; i < 6; i++) {
					Dust.NewDustPerfect(target.Hitbox.ClosestPointInRect(player.MountedCenter), DustID.GreenFairy, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.1f).noGravity = true;
				}
			}
		}
	}

	/// <summary>Acorn from the slingshot. Bounces twice.</summary>
	public class AcornShot : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.22f, 12f);
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 2) {
				return true;
			}
			SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.4f, Pitch = 0.5f }, Projectile.position);
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X * 0.7f;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			return false;
		}

		/// <summary>Trick shots: each bounce before the hit adds 40% damage.</summary>
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 1f + 0.4f * Projectile.ai[0];
	}

	/// <summary>Verdant Wand leaf: weak homing.</summary>
	public class VerdantLeaf : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f, true);
				if (target != null) {
					float speed = Projectile.velocity.Length();
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.05f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 + (float)System.Math.Sin(Projectile.ai[0] * 0.3f) * 0.3f;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GrassBlades, 0, 0, 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Four leaves on one enemy within 3 seconds make it bloom: a burst of leaves, and 2 life for you.</summary>
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer || target.lifeMax <= 5 || target.friendly) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.leafHits++;
			r.leafTime = 180;
			if (r.leafHits >= 4) {
				r.leafHits = 0;
				Player owner = Main.player[Projectile.owner];
				owner.Heal(2);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 50f, Projectile.damage, 1f, Projectile.owner, W5Style.Leaf, DamageClass.Magic);
			}
		}
	}

	/// <summary>
	/// Lingering spore cloud. Used by Mycelium, the Spore Wand, the Sporeweave set and the Sporeburst Potion.
	/// The spawner sets DamageType. ai[0] = scale (0 means 1).
	/// </summary>
	public class FriendlySporeCloud : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/SporeCloud";

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
			Projectile.alpha = 255;
		}

		public override void AI() {
			// First tick on every client: apply the size passed in ai[0].
			if (Projectile.localAI[0] == 0f && Projectile.ai[0] > 0f) {
				Projectile.scale = Projectile.ai[0];
				Projectile.Resize((int)(40 * Projectile.scale), (int)(40 * Projectile.scale));
			}
			Projectile.localAI[0]++;
			Projectile.velocity *= 0.92f;
			Projectile.alpha = Projectile.localAI[0] < 10 ? (int)MathHelper.Lerp(255, 70, Projectile.localAI[0] / 10f)
				: Projectile.timeLeft < 20 ? (int)MathHelper.Lerp(255, 70, Projectile.timeLeft / 20f) : 70;
			Projectile.frame = (int)(Projectile.localAI[0] / 8) % 3;
			Projectile.rotation += 0.02f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(140, 200, 255), 0.6f) * Projectile.Opacity;
	}

	/// <summary>Small glowing spore bullet (Shroomshot burst, Glowcap minion).</summary>
	public class FriendlySpore : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/SporeBullet";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Mycelium yoyo. Leaves spore puffs while out.</summary>
	public class MyceliumYoyo : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 6f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 220f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 11f;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.aiStyle = ProjAIStyleID.Yoyo;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void PostAI() {
			Projectile.localAI[1]++;
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] % 24 == 0) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<FriendlySporeCloud>(), (int)(Projectile.damage * 0.4f), 0f, Projectile.owner, 0.6f);
				p.DamageType = DamageClass.MeleeNoSpeed;
				p.timeLeft = 60;
			}
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}
	}

	/// <summary>Shroomshot's converted musket ball. Bursts into three spores on impact.</summary>
	public class SporeRound : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			bool giant = Projectile.scale > 1.3f; // the Shroomshot's every-eighth giant round
			if (giant) {
				Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(),
					Projectile.damage / 2, 0f, Projectile.owner, 1.3f);
				cloud.DamageType = DamageClass.Ranged;
			}
			for (int i = 0; i < (giant ? 7 : 3); i++) {
				Vector2 vel = Main.rand.NextVector2CircularEdge(5f, 5f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity * 0.5f, vel,
					ModContent.ProjectileType<FriendlySpore>(), (int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
			}
		}
	}
}
