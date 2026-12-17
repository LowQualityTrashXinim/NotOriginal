using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>
	/// General friendly bolt for wave 6 weapons. Takes its damage class from the item or projectile that spawned it.
	/// ai[0] = colour (<see cref="HColor"/>), ai[1] = behaviour, ai[2] = split count on death (small homing shards).
	/// Behaviours: 0 straight, 1 homing, 2 gravity, 3 accelerating, 4 feint (slow down, then dash at the nearest enemy),
	/// 5 rewind (flies back along its path after 35 ticks, able to hit again), 6 blink (vanishes, then reappears behind the nearest enemy).
	/// </summary>
	public class FOrb : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Item != null) {
				Projectile.DamageType = use.Item.DamageType;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent }) {
				Projectile.DamageType = parent.DamageType;
			}
		}

		protected int Behaviour => (int)Projectile.ai[1];

		public override void AI() {
			Projectile.localAI[0]++;
			float t = Projectile.localAI[0];
			switch (Behaviour) {
				case 1: {
					NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 420f);
					if (target != null && t > 8) {
						float speed = Math.Max(6f, Projectile.velocity.Length());
						Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed, 0.08f);
					}
					break;
				}
				case 2:
					Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
					break;
				case 3:
					if (Projectile.velocity.Length() < 24f) {
						Projectile.velocity *= 1.04f;
					}
					break;
				case 4:
					if (t < 22) {
						Projectile.velocity *= 0.9f;
					}
					else if (t == 22 && Projectile.owner == Main.myPlayer) {
						NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
						Vector2 dir = target != null ? (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) : Projectile.velocity.SafeNormalize(Vector2.UnitX);
						Projectile.velocity = dir * 20f;
						Projectile.netUpdate = true;
					}
					break;
				case 5:
					if (t == 35) {
						Projectile.velocity = -Projectile.velocity;
						for (int i = 0; i < Main.maxNPCs; i++) {
							Projectile.localNPCImmunity[i] = 0;
						}
					}
					break;
				case 6:
					if (t < 10) {
						Projectile.Opacity = 1f - t / 10f;
					}
					else if (t == 12 && Projectile.owner == Main.myPlayer) {
						NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 900f);
						if (target != null) {
							Vector2 behind = target.Center + (target.Center - Main.player[Projectile.owner].Center).SafeNormalize(Vector2.UnitX) * 90f;
							Projectile.Center = behind;
							Projectile.velocity = (target.Center - behind).SafeNormalize(Vector2.UnitX) * 16f;
							Projectile.netUpdate = true;
						}
					}
					else if (t > 12) {
						Projectile.Opacity = Math.Min(1f, Projectile.Opacity + 0.2f);
					}
					break;
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, HColor.Of(Projectile.ai[0]).ToVector3() * 0.35f);
		}

		public override bool? CanDamage() => Behaviour == 6 && Projectile.localAI[0] < 12 ? false : null;

		public override void OnKill(int timeLeft) {
			int split = (int)Projectile.ai[2];
			if (split > 0 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < split; i++) {
					Vector2 v = (MathHelper.TwoPi * i / split + Main.rand.NextFloat(0.4f)).ToRotationVector2() * 7f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<FShard>(),
						Math.Max(1, Projectile.damage / 2), 0f, Projectile.owner, Projectile.ai[0], 1);
					p.DamageType = Projectile.DamageType;
					p.scale = 0.7f;
					p.timeLeft = 60;
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(3f, 3f), 100, HColor.Of(Projectile.ai[0]), 0.9f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, HColor.Of(Projectile.ai[0]));
			return false;
		}
	}

	/// <summary>Pointed version of <see cref="FOrb"/>, facing its direction of travel.</summary>
	public class FShard : FOrb
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HShard";

		public override void AI() {
			base.AI();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	/// <summary>Friendly shockwave that runs along the ground. ai[0] = colour. The spawner sets DamageType.</summary>
	public class FWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HWave";

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = 0f;
			if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Bottom.Y - 8f, out float ground)) {
				Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Grass, 0, -3f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, HColor.Of(Projectile.ai[0]), 0.6f) * Projectile.Opacity, 0f,
				tex.Size() / 2f, 1f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>A burst that goes off after ai[0] ticks. ai[1] = radius, ai[2] = <see cref="W5Style"/>. The spawner sets DamageType.</summary>
	public class DelayedBurst : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			W5Style style = (W5Style)(int)Projectile.ai[2];
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(Projectile.ai[1], Projectile.ai[1]);
				Dust.NewDustPerfect(Projectile.Center + off, W5.DustOf(style), -off * 0.02f, 100, default, 0.9f).noGravity = true;
			}
			if (Projectile.localAI[0] >= Projectile.ai[0]) {
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[1], Projectile.damage, 3f, Projectile.owner, style, Projectile.DamageType);
				}
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>Thornspitter's thorn bush: grows where a seed lands and pricks anything inside it.</summary>
	public class ThornBush : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 120 - Projectile.timeLeft) / 10f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}

	/// <summary>Thornspitter's seed round. Plants a thorn bush where it lands.</summary>
	public class SeedRound : FOrb
	{
		public override void OnKill(int timeLeft) {
			base.OnKill(timeLeft);
			if (Projectile.owner == Main.myPlayer) {
				Vector2 spot = Projectile.Center;
				if (WorldHelper.TryFindGround(spot.X, spot.Y, out float ground) && ground - spot.Y < 120f) {
					spot.Y = ground - 13f;
				}
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero, ModContent.ProjectileType<ThornBush>(), Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}

	/// <summary>Gearsaw: a thrown gear that grinds through enemies and comes back.</summary>
	public class GearsawProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 8;
		}

		public override void PostAI() {
			Projectile.rotation += 0.4f;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Copper, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}

	/// <summary>Khopesh of Kings: a khopesh that circles you once, then flies at the cursor.</summary>
	public class OrbitingKhopesh : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/KhopeshOfKings";

		public override void SetDefaults() {
			Projectile.width = 36;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] <= 40) {
				float a = Projectile.ai[0] + Projectile.localAI[0] / 40f * MathHelper.TwoPi;
				Projectile.Center = owner.Center + a.ToRotationVector2() * 70f;
				Projectile.velocity = Vector2.Zero;
			}
			else if (Projectile.localAI[0] == 41 && Projectile.owner == Main.myPlayer) {
				Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f;
				Projectile.netUpdate = true;
			}
			Projectile.rotation += 0.45f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.15f);
		}
	}


	/// <summary>Sunbarge Bow arrow: calls a sunbeam down on whatever it hits.</summary>
	public class SunArrow : FShard
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Beam(Projectile.GetSource_FromThis(), target.Center - new Vector2(0, 700f), target.Center + new Vector2(0, 100f), Projectile.damage / 2,
					Projectile.owner, W5Style.Light, Projectile.DamageType, 18);
			}
		}
	}

	/// <summary>Corona Rifle round: leaves a ring of light on hit.</summary>
	public class CoronaRound : FOrb
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 60f, (int)(Projectile.damage * 0.4f), 1f, Projectile.owner, W5Style.Light, Projectile.DamageType, target.whoAmI);
			}
		}
	}

	/// <summary>Sextant Gun round: after a hit, bounces on to the next enemy. ai[2] = bounces left.</summary>
	public class SextantRound : FShard
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[2] <= 0 || Projectile.owner != Main.myPlayer) {
				return;
			}
			NPC next = W5.ClosestExcept(target.Center, 600f, target.whoAmI);
			if (next != null) {
				Projectile.ai[2]--;
				Projectile.penetrate++;
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Math.Max(12f, Projectile.velocity.Length());
				Projectile.netUpdate = true;
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, Main.rand.NextVector2Circular(3f, 3f), 100, default, 0.9f).noGravity = true;
			}
		}
	}

	/// <summary>Bloomheart petal: heals its owner 1 life on hit.</summary>
	public class HealPetal : FShard
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner == Main.myPlayer && owner.statLife < owner.statLifeMax2 && target.lifeMax > 5 && !target.friendly) {
				owner.statLife++;
				owner.HealEffect(1);
			}
		}
	}

	/// <summary>Duskflare: bursts into eclipse fire and three homing moths.</summary>
	public class Duskflare : FOrb
	{
		public override void OnSpawn(IEntitySource source) {
			base.OnSpawn(source);
			Projectile.ai[0] = HColor.Eclipse;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 100f, Projectile.damage, 3f, Projectile.owner, W5Style.Void, Projectile.DamageType);
			for (int i = 0; i < 3; i++) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Main.rand.NextVector2CircularEdge(6f, 6f),
					ModContent.ProjectileType<FOrb>(), Projectile.damage / 3, 0f, Projectile.owner, HColor.Eclipse, 1);
				p.DamageType = Projectile.DamageType;
			}
		}
	}

	/// <summary>Sunstaff orb: drifts slowly and pulses light every third of a second.</summary>
	public class PulsingSun : FOrb
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
			Projectile.scale = 1.6f;
		}

		public override void OnSpawn(IEntitySource source) {
			base.OnSpawn(source);
			Projectile.ai[0] = HColor.Sand;
		}

		public override void AI() {
			base.AI();
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] % 20 == 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 1f, Projectile.owner, W5Style.Light, Projectile.DamageType);
			}
		}
	}

	// ------------------------------------------------------------------ minions
	/// <summary>Burrowling Staff: a mole that waits underground and bursts up beneath enemies.</summary>
	public class BurrowlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<BurrowlingBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			NPC target = FindTarget(owner, 500f);
			Projectile.ai[1]++;
			int cycle = (int)Projectile.ai[1] % 70;
			if (target == null) {
				Vector2 idle = owner.Bottom + new Vector2((16 + Projectile.minionPos * 24) * -owner.direction, -10f);
				MoveTowards(idle, 8f, 10f);
				KeepTidy(owner, idle);
			}
			else if (cycle == 0) {
				Projectile.Center = target.Bottom + new Vector2(Main.rand.NextFloat(-10, 10), 30f);
				Projectile.velocity = new Vector2(0, -9f);
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt, 0, -3f);
				}
			}
			else {
				Projectile.velocity.Y += 0.35f;
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.spriteDirection = owner.direction;
		}
	}

	public class MosslingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<MosslingBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 44f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 8f, 15f);
			}
			else if (Projectile.ai[1] % 50 < 18) {
				MoveTowards(target.Center, 14f, 4f);
			}
			else {
				MoveTowards(target.Center + new Vector2(0, -100f), 8f, 12f);
			}
			Projectile.rotation += Projectile.velocity.X * 0.04f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 120);
	}

	/// <summary>Squire's Banner: a squire that charges in with a lance.</summary>
	public class SquireMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<SquireBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 30f, 32f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 9f, 15f);
			}
			else if (Projectile.ai[1] % 60 < 20) {
				MoveTowards(target.Center, 17f, 3f);
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.Center.X < target.Center.X ? -1 : 1) * 160f, -40f), 10f, 12f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
		}
	}

	public class MothMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<MothBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 22;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 700f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				MoveTowards(target.Center + (Projectile.ai[1] * 0.04f + Projectile.minionPos).ToRotationVector2() * 160f, 12f, 12f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 30 == 0) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 9f,
						ModContent.ProjectileType<FOrb>(), Projectile.damage, 1f, Projectile.owner, HColor.Eclipse, 1);
					p.DamageType = DamageClass.Summon;
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 5) % 2;
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
		}
	}

	/// <summary>Choir of the Forsaken: an angel that sings rings of light at enemies.</summary>
	public class ChoirAngel : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ChoirBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 28;
			Projectile.height = 34;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 70f, 36f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 800f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.minionPos - 1) * 80f, -180f), 12f, 14f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 40 == 0) {
					W5.Burst(Projectile.GetSource_FromThis(), target.Center, 90f, Projectile.damage, 2f, Projectile.owner, W5Style.Light, DamageClass.Summon);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.8f, 0.75f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.7f);
	}

	/// <summary>Drone Remote: a hovering drone that fires lasers.</summary>
	public class RemoteDrone : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<RemoteDroneBuff>();

		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/GyroDrone";

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 18;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 60f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.Center.X < target.Center.X ? -1 : 1) * 200f, -120f), 10f, 15f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 25 == 0) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f,
						ModContent.ProjectileType<DroneLaser>(), Projectile.damage, 1f, Projectile.owner);
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 3) % 2;
		}
	}

	// ------------------------------------------------------------------ sentries
	/// <summary>Shared floating sentry: stays where it was placed and fires at the nearest enemy every <see cref="Rate"/> ticks.</summary>
	public abstract class W6AirSentry : ModProjectile
	{
		protected abstract int Rate { get; }
		protected virtual float Range => 600f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 30;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
		}

		public override bool? CanDamage() => false;

		protected abstract void Fire(NPC target);

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Player owner = Main.player[Projectile.owner];
			NPC target = null;
			if (owner.HasMinionAttackTargetNPC && Vector2.Distance(Main.npc[owner.MinionAttackTargetNPC].Center, Projectile.Center) < Range) {
				target = Main.npc[owner.MinionAttackTargetNPC];
			}
			target ??= TargetingHelper.ClosestTarget(Projectile.Center, Range, true);
			if (target != null && Projectile.ai[0] >= Rate) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					Fire(target);
				}
			}
			Projectile.position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + Projectile.whoAmI) * 0.2f;
		}

		protected Projectile Bolt(NPC target, float speed, int color, int behaviour = 0, bool shard = false) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed,
				shard ? ModContent.ProjectileType<FShard>() : ModContent.ProjectileType<FOrb>(), Projectile.damage, 1f, Projectile.owner, color, behaviour);
			p.DamageType = DamageClass.Summon;
			return p;
		}
	}

	public class KeeperLantern : W6AirSentry
	{
		protected override int Rate => 45;

		protected override void Fire(NPC target) => Bolt(target, 7f, HColor.Wisp, 1);

		public override void PostAI() => Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
	}

	public class CompassSentry : W6AirSentry
	{
		protected override int Rate => 70;

		protected override void Fire(NPC target) {
			float start = (target.Center - Projectile.Center).ToRotation();
			for (int i = 0; i < 4; i++) {
				Vector2 end = Projectile.Center + (start + MathHelper.PiOver2 * i).ToRotationVector2() * 500f;
				W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, end, Projectile.damage, Projectile.owner, W5Style.Star, DamageClass.Summon, 16);
			}
		}
	}

	public class WraithbellSentry : W6AirSentry
	{
		protected override int Rate => 60;
		protected override float Range => 260f;

		protected override void Fire(NPC target) {
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 240f, Projectile.damage, 3f, Projectile.owner, W5Style.Music, DamageClass.Summon);
		}
	}

	public class ClockSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 36;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			NPC target = SentryTarget(650f);
			if (target != null && Main.GameUpdateCount % 30 == 0 && Projectile.owner == Main.myPlayer) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX) * 12f,
					ModContent.ProjectileType<FShard>(), Projectile.damage, 1f, Projectile.owner, HColor.Brass);
				p.DamageType = DamageClass.Summon;
			}
			Projectile.rotation = 0f;
		}
	}

	public class PodSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 32;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			NPC target = SentryTarget(600f);
			if (target != null && Projectile.ai[0] >= 30 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				for (int i = -1; i <= 1; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top,
						(target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX).RotatedBy(i * 0.2f) * 10f, ModContent.ProjectileType<FShard>(),
						Projectile.damage, 1f, Projectile.owner, HColor.Petal, 1);
					p.DamageType = DamageClass.Summon;
				}
			}
		}
	}

	public class CanopicJar : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 34;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			NPC target = SentryTarget(700f);
			if (target != null && Projectile.ai[0] >= 40 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, new Vector2(Main.rand.NextFloat(-3, 3), -6f),
					ModContent.ProjectileType<FOrb>(), Projectile.damage, 1f, Projectile.owner, HColor.Sand, 1);
				p.DamageType = DamageClass.Summon;
				p.timeLeft = 240;
			}
		}
	}

	public class ShadeWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ShadeTag>();
		protected override Color LineColor => new Color(120, 110, 200);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 26;
			Projectile.WhipSettings.RangeMultiplier = 1.5f;
		}
	}
}
