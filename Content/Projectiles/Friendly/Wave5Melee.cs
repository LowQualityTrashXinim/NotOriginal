using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Glowcap Mace: a glowing mushroom that bounces along the ground three times.</summary>
	public class BouncingCap : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		/// <summary>ai[1] = 1 once the mace has batted this cap at an enemy (see GlowcapMace.MeleeEffects).</summary>
		public bool Batted => Projectile.ai[1] == 1;

		public void Bat(Vector2 velocity) {
			Projectile.ai[1] = 1;
			Projectile.velocity = velocity;
			Projectile.damage *= 2;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item56 with { Pitch = 0.8f }, Projectile.Center);
		}

		public override void AI() {
			if (!Batted || Projectile.timeLeft < 70) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 12f);
			}
			Projectile.rotation += Projectile.velocity.X * 0.05f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.6f);
			if (Batted && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, -Projectile.velocity * 0.2f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 3) {
				return true;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -Math.Abs(oldVelocity.Y) * 0.75f - 2f;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.4f, Pitch = 0.4f }, Projectile.Center);
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}

	/// <summary>Forgebrand's molten arc.</summary>
	public class MoltenArc : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.96f;
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 15f);
			Lighting.AddLight(Projectile.Center, 1f, 0.5f, 0.1f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.4f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire3, 240);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 220, 160, 120) * Projectile.Opacity;
	}

	/// <summary>Riptide Trident thrust. Hits open a whirlpool on the target.</summary>
	public class RiptideTridentProjectile : W5Spear
	{
		protected override float MaxReach => 100f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int type = ModContent.ProjectileType<Whirlpool>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == Projectile.owner) {
					p.Kill();
				}
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, type, Projectile.damage / 3, 0f, Projectile.owner);
		}
	}

	/// <summary>A small whirlpool that drags non-boss enemies inward and grinds them.</summary>
	public class Whirlpool : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 70;
			Projectile.height = 70;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.rotation -= 0.25f;
			Projectile.frame = (int)(Projectile.timeLeft / 5) % 3;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 100 - Projectile.timeLeft) / 12f);
			W5Pull.PullNonBosses(Projectile.Center, 170f, 2.2f);
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(40f, 40f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.DungeonWater, off.RotatedBy(1.4f) * 0.08f, 100, default, 1.1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f) * 0.85f * Projectile.Opacity;
	}

	/// <summary>Server-side pull used by whirlpools and the Gravity Well. Moves non-boss enemies directly so their own AI can't undo it.</summary>
	public static class W5Pull
	{
		public static void PullNonBosses(Vector2 center, float range, float strength) {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy() || npc.boss || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || npc.knockBackResist <= 0f) {
					continue;
				}
				Vector2 d = center - npc.Center;
				float dist = d.Length();
				if (dist < range && dist > 8f) {
					npc.position += d / dist * Math.Min(strength, dist);
					if (Main.GameUpdateCount % 12 == 0) {
						npc.netUpdate = true;
					}
				}
			}
		}
	}

	/// <summary>Glimmer Saber mote. ai[0] = 0 while circling, 1 once launched.</summary>
	public class PixieMote : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active) {
				Projectile.Kill();
				return;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.7f);
			if (Projectile.ai[0] == 0f) {
				int index = 0;
				int count = 0;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == Type && p.owner == Projectile.owner && p.ai[0] == 0f) {
						if (p.whoAmI < Projectile.whoAmI) {
							index++;
						}
						count++;
					}
				}
				float angle = Main.GlobalTimeWrappedHourly * 3f + MathHelper.TwoPi * index / Math.Max(1, count);
				Vector2 goal = owner.Center + angle.ToRotationVector2() * 46f;
				Projectile.velocity = (goal - Projectile.Center) * 0.3f;
			}
			else {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 16f, 0.08f);
				}
				if (Projectile.timeLeft > 90) {
					Projectile.timeLeft = 90;
				}
			}
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.PinkFairy, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 220, 255, 100), 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Hoarfrost yoyo. Hangs icicles in the air as it spins.</summary>
	public class HoarfrostYoyo : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 10f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 260f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 14f;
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
			int icicle = ModContent.ProjectileType<HangingIcicle>();
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] % 30 == 0 && Main.player[Projectile.owner].ownedProjectileCounts[icicle] < 6) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, icicle, (int)(Projectile.damage * 0.8f), 1f, Projectile.owner);
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.7f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 90);
	}

	/// <summary>An icicle hanging in the air. Drops when an enemy passes beneath it. ai[0] = 1 once falling.</summary>
	public class HangingIcicle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1f ? null : false;

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Math.Min(1f, (300 - Projectile.timeLeft) / 10f);
				if (Projectile.owner == Main.myPlayer) {
					foreach (NPC npc in Main.ActiveNPCs) {
						if (npc.CanBeChasedBy() && Math.Abs(npc.Center.X - Projectile.Center.X) < npc.width / 2f + 10f
							&& npc.Center.Y > Projectile.Center.Y && npc.Center.Y - Projectile.Center.Y < 320f) {
							Projectile.ai[0] = 1f;
							Projectile.timeLeft = 60;
							Projectile.netUpdate = true;
							break;
						}
					}
				}
			}
			else {
				Projectile.tileCollide = true;
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.8f, 18f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.35f }, Projectile.Center);
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Ice).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * Projectile.Opacity;
	}

	/// <summary>Returning Refrain boomerang. ai[2] = 1 for the echo, which flies the same throw again.</summary>
	public class RefrainBoomerang : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.DamageType = DamageClass.Melee;
		}

		private float throwAngle;

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			throwAngle = Projectile.velocity.ToRotation();
		}

		public override void PostAI() {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[2] == 0f && Projectile.owner == Main.myPlayer) {
				Player owner = Main.player[Projectile.owner];
				Vector2 v = throwAngle.ToRotationVector2() * 15f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.Center, v, Type, (int)(Projectile.damage * 0.7f), Projectile.knockBack, Projectile.owner, 0f, 0f, 1f);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Projectile.ai[2] == 1f ? new Color(190, 170, 255, 120) : null;
	}

	/// <summary>Palimpsest ink wave.</summary>
	public class InkWave : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 36;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Inked>(), 120);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.3f) * Projectile.Opacity;
	}

	/// <summary>
	/// Skyfall Maul. Rises out of sight, then falls on the target point (ai[0], ai[1]) and explodes.
	/// localAI[0]: 0 rising, 1 falling, 2 exploding.
	/// </summary>
	public class MeteorMaul : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.localAI[0] == 0f ? false : null;

		public override void AI() {
			Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			switch ((int)Projectile.localAI[0]) {
				case 0:
					Projectile.velocity.Y -= 0.6f;
					Projectile.rotation += 0.4f;
					if (Projectile.Center.Y < target.Y - 700f || Projectile.timeLeft < 200) {
						Projectile.localAI[0] = 1f;
						Projectile.Center = target + new Vector2(Main.rand.NextFloat(-60f, 60f), -650f);
						Projectile.velocity = (target - Projectile.Center).SafeNormalize(Vector2.UnitY) * 24f;
						for (int i = 0; i < Projectile.oldPos.Length; i++) {
							Projectile.oldPos[i] = Projectile.position;
						}
					}
					break;
				case 1:
					Projectile.rotation += 0.5f;
					Lighting.AddLight(Projectile.Center, 1f, 0.7f, 0.3f);
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.6f).noGravity = true;
					bool reached = Projectile.Center.Y >= target.Y - 8f;
					bool hitGround = Projectile.Center.Y > target.Y - 300f && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);
					if (reached || hitGround) {
						Explode();
					}
					break;
			}
		}

		private void Explode() {
			Projectile.localAI[0] = 2f;
			Projectile.velocity = Vector2.Zero;
			Projectile.alpha = 255;
			Projectile.Resize(180, 180);
			Projectile.timeLeft = 3;
			SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
			for (int i = 0; i < 40; i++) {
				Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.Torch : DustID.YellowStarDust, Main.rand.NextVector2Circular(9f, 9f), 100, default, 1.8f).noGravity = true;
			}
			if (Main.netMode != NetmodeID.Server) {
				Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, 5f, 6f, 15, 800f));
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.localAI[0] == 2f) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.localAI[0] == 1f ? new Color(255, 200, 140) : lightColor, Projectile.localAI[0] == 1f ? 0.5f : 0f, 0.05f);
			return false;
		}
	}

	/// <summary>Eventide by day: a spinning sun disc that burns.</summary>
	public class SunDisc : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 70;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.35f;
			Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.3f);
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 260f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length(), 0.05f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Daybreak, 180);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 240, 200, 150);
	}

	/// <summary>Eventide by night: a fast crescent moon that passes through walls and many enemies.</summary>
	public class CrescentMoon : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 6;
			Projectile.timeLeft = 50;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.9f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Chilled>(), 120);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 220, 255, 140), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Mirrorpike thrust. The mirrored copy (ai[2] = 1) thrusts behind you.</summary>
	public class MirrorpikeProjectile : W5Spear
	{
		protected override float MaxReach => 130f;

		protected override void ExtraAI(Player player) {
			Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.7f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Silver, 0, 0, 100, default, 1f).noGravity = true;
			}
		}
	}

	/// <summary>Genesis: a point of light left at the cursor. Fades after 6 s; deals light damage on contact.</summary>
	public class GenesisPoint : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 360;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Projectile.rotation += 0.05f;
			Projectile.scale = 1f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f) * 0.12f;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.8f);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 120);
	}
}
