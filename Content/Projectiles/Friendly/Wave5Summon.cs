using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Owlet Staff: an owl that swoops at enemies in wide arcs.</summary>
	public class OwletMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<OwletBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 500 ? 12f : 6f, 20f);
			}
			else {
				// Swoop: aim past the target, curving sideways.
				float side = (float)Math.Sin(Projectile.ai[1] * 0.06f) * 90f;
				Vector2 perp = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
				MoveTowards(target.Center + perp * side, 11f, 9f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 6) % 2;
		}
	}

	public class MycelialLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<MycelialTag>();
		protected override Color LineColor => new Color(90, 156, 255);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 16;
			Projectile.WhipSettings.RangeMultiplier = 0.9f;
		}
	}

	public class ChorusLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ChorusTag>();
		protected override Color LineColor => new Color(190, 170, 255);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1.15f;
		}
	}

	public class FortissimoProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<FortissimoTag>();
		protected override Color LineColor => new Color(255, 160, 220);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 24;
			Projectile.WhipSettings.RangeMultiplier = 1.45f;
		}
	}

	/// <summary>Shared ground sentry: falls to rest and never deals contact damage.</summary>
	public abstract class W5GroundSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.friendly = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		protected void Settle() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
		}

		protected NPC SentryTarget(float range) {
			Player owner = Main.player[Projectile.owner];
			if (owner.HasMinionAttackTargetNPC) {
				NPC npc = Main.npc[owner.MinionAttackTargetNPC];
				if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < range) {
					return npc;
				}
			}
			return TargetingHelper.ClosestTarget(Projectile.Center, range, true);
		}
	}

	/// <summary>Sun Obelisk: sweeps a beam of sunlight back and forth across its target. ai[0] = beam angle, ai[1] = active flag.</summary>
	public class SunObelisk : W5GroundSentry
	{
		public const float BeamLength = 520f;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 50;
		}

		private Vector2 Eye => Projectile.Top + new Vector2(0, 8);

		public override void AI() {
			Settle();
			Projectile.localAI[0]++;
			NPC target = SentryTarget(BeamLength);
			if (target == null) {
				Projectile.ai[1] = 0f;
				return;
			}
			Projectile.ai[1] = 1f;
			float baseAngle = (target.Center - Eye).ToRotation();
			Projectile.ai[0] = baseAngle + (float)Math.Sin(Projectile.localAI[0] * 0.05f) * 0.45f;
			Vector2 end = Eye + Projectile.ai[0].ToRotationVector2() * BeamLength;
			Lighting.AddLight(Vector2.Lerp(Eye, end, 0.5f), 0.8f, 0.7f, 0.3f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Vector2.Lerp(Eye, end, Main.rand.NextFloat()), DustID.GoldFlame, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.ai[1] != 1f) {
				return false;
			}
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Eye, Eye + Projectile.ai[0].ToRotationVector2() * BeamLength, 12f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[1] == 1f) {
				Vector2 end = Eye + Projectile.ai[0].ToRotationVector2() * BeamLength;
				W5.DrawLine(Eye, end, new Color(255, 220, 120, 0) * 0.5f, 10f);
				W5.DrawLine(Eye, end, new Color(255, 255, 230, 0) * 0.8f, 3f);
			}
			return true;
		}
	}

	/// <summary>Cryo Totem: releases a freezing pulse every second while enemies are near.</summary>
	public class CryoTotem : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 44;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.6f);
			if (Projectile.ai[0] >= 60 && SentryTarget(220f) != null) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 200f, Projectile.damage, 1f, Projectile.owner, W5Style.Ice, DamageClass.Summon);
				}
			}
		}
	}

	/// <summary>Ember Bat: flits around its target in tight loops and sets it on fire.</summary>
	public class EmberBat : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<EmberBatBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 40f, 22f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle + new Vector2(0, (float)Math.Sin(Projectile.ai[1] * 0.1f) * 8f), 9f, 14f);
			}
			else {
				float angle = Projectile.ai[1] * 0.15f + Projectile.minionPos * 2.1f;
				float radius = 20f + 30f * (float)Math.Abs(Math.Sin(Projectile.ai[1] * 0.05f + Projectile.minionPos));
				MoveTowards(target.Center + angle.ToRotationVector2() * radius, 14f, 6f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 4) % 3;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);
	}

	/// <summary>Jellyfish: drifts near enemies and zaps everything around it.</summary>
	public class JellyfishMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<JellyfishBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 26;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 56f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 500f);
			Projectile.ai[1]++;
			Projectile.ai[0]++;
			// Pulsing swim: speed comes in bursts.
			float pulse = (float)Math.Max(0, Math.Sin(Projectile.ai[1] * 0.1f));
			if (target == null) {
				MoveTowards(idle, 4f + pulse * 4f, 20f);
			}
			else {
				MoveTowards(target.Center + new Vector2(0, -50f), 3f + pulse * 6f, 16f);
				if (Projectile.ai[0] >= 40 && Vector2.Distance(target.Center, Projectile.Center) < 110f) {
					Projectile.ai[0] = 0;
					if (Projectile.owner == Main.myPlayer) {
						W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 100f, Projectile.damage, 1f, Projectile.owner, W5Style.Electric, DamageClass.Summon);
					}
				}
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.frame = pulse > 0.5f ? 1 : 0;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.8f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * 0.9f;
	}

	/// <summary>Paper Crane: flies in a V behind you, then dives at enemies every second and a half.</summary>
	public class PaperCrane : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<PaperCraneBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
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
			int slot = Projectile.minionPos;
			int row = slot / 2 + 1;
			float sideSign = slot % 2 == 0 ? 1 : -1;
			Vector2 formation = owner.Center + new Vector2(-owner.direction * row * 22f, -60f - row * 12f) + new Vector2(sideSign * row * 10f, 0);
			KeepTidy(owner, formation);
			NPC target = FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(formation, 10f, 12f);
				Projectile.ai[0] = 0;
			}
			else {
				Projectile.ai[0]++;
				float phase = (Projectile.ai[0] + slot * 15) % 90;
				if (phase < 25) {
					MoveTowards(target.Center, 18f, 4f); // dive
				}
				else {
					MoveTowards(target.Center + new Vector2(sideSign * 80f, -130f), 10f, 12f); // climb back up
				}
			}
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
		}
	}

	/// <summary>Starling: loops through enemies, leaving a trail of stardust.</summary>
	public class StarlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<StarlingBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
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
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				float angle = Projectile.ai[1] * 0.08f + Projectile.minionPos;
				MoveTowards(target.Center + angle.ToRotationVector2() * 90f, 15f, 10f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 8 == 0) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CometDust>(),
						Projectile.damage / 3, 0f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 5) % 2;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		}
	}

	/// <summary>Twin Mirror half. ai[0] = side (0 or 1). Two halves share one minion slot and strike from opposite sides at once.</summary>
	public class MirrorHalf : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<TwinMirrorBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 30;
			Projectile.minionSlots = 0.5f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			float side = Projectile.ai[0] == 0f ? 1f : -1f;
			Vector2 idle = owner.Center + new Vector2(side * (30f + Projectile.minionPos * 6f), -40f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			// Every half's timing comes from the game clock, so a pair always moves together.
			float phase = Main.GameUpdateCount % 60;
			if (target == null) {
				MoveTowards(idle, 10f, 12f);
			}
			else if (phase < 40) {
				MoveTowards(target.Center + new Vector2(side * 140f, 0f), 14f, 8f); // line up on opposite sides
			}
			else {
				MoveTowards(target.Center - new Vector2(side * 140f, 0f), 26f, 3f); // cross through together
			}
			Projectile.rotation = Projectile.velocity.X * 0.03f;
			Projectile.spriteDirection = (int)side;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.45f, 0.6f);
		}
	}

	/// <summary>Progenitor: grows one stage every 10 seconds it stays out (up to 4), hitting harder each stage.</summary>
	public class ProgenitorMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ProgenitorBuff>();
		public int Stage => Math.Min(4, 1 + (int)(Projectile.localAI[0] / 600));

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			int before = Stage;
			Projectile.localAI[0]++;
			if (Stage > before) {
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = -0.3f + Stage * 0.15f }, Projectile.Center);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(5f, 5f), 100, Main.hslToRgb(i / 20f, 0.8f, 0.7f), 1.2f).noGravity = true;
				}
			}
			Projectile.scale = 0.7f + 0.15f * Stage;
			Vector2 idle = IdlePosition(owner, 60f, 40f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 700f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 12f, 16f);
			}
			else if (Projectile.ai[1] % 45 < 15) {
				MoveTowards(target.Center, 18f + Stage * 2f, 4f);
			}
			else {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 140f, 12f, 12f);
			}
			Projectile.rotation += 0.05f * Stage;
			Lighting.AddLight(Projectile.Center, 0.3f * Stage, 0.3f * Stage, 0.3f * Stage);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.7f + 0.3f * Stage;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}
}
