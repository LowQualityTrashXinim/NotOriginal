using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Weapons;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Dandelion Wand puff: drifts, then bursts into seeds when an enemy comes close.</summary>
	public class DandelionPuff : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 360;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.velocity.Y += (float)Math.Sin(Projectile.timeLeft * 0.08f) * 0.03f;
			Projectile.rotation += 0.02f;
			if (Projectile.owner == Main.myPlayer && TargetingHelper.ClosestTarget(Projectile.Center, 90f) != null) {
				Projectile.Kill();
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 6; i++) {
				Vector2 v = (MathHelper.TwoPi * i / 6f + Main.rand.NextFloat(0.3f)).ToRotationVector2() * 7f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<DandelionSeed>(), Projectile.damage, 1f, Projectile.owner);
			}
		}
	}

	public class DandelionSeed : ModProjectile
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
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity *= 0.98f;
		}
	}

	/// <summary>Lumen Lamp: a held cone of light. Damages enemies inside a 300 px, 22 degree cone.</summary>
	public class LumenBeam : ModProjectile
	{
		public const float Range = 300f;
		public const float HalfAngle = 0.38f;

		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner == Main.myPlayer) {
				if (!owner.channel || owner.noItems || owner.CCed || owner.dead) {
					Projectile.Kill();
					return;
				}
				Projectile.localAI[0]++;
				if (Projectile.localAI[0] % 12 == 0 && !owner.CheckMana(owner.HeldItem.mana, true)) {
					Projectile.Kill();
					return;
				}
				float aim = (Main.MouseWorld - owner.MountedCenter).ToRotation();
				if (Math.Abs(MathHelper.WrapAngle(aim - Projectile.ai[0])) > 0.01f) {
					Projectile.ai[0] = aim;
					Projectile.netUpdate = true;
				}
			}
			Projectile.timeLeft = 2;
			Projectile.Center = owner.MountedCenter;
			owner.heldProj = Projectile.whoAmI;
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.ChangeDir(Math.Cos(Projectile.ai[0]) >= 0 ? 1 : -1);
			owner.itemRotation = (float)Math.Atan2(Math.Sin(Projectile.ai[0]) * owner.direction, Math.Cos(Projectile.ai[0]) * owner.direction);
			Vector2 dir = Projectile.ai[0].ToRotationVector2();
			for (int i = 0; i < 3; i++) {
				float d = Main.rand.NextFloat(40f, Range);
				Vector2 pos = owner.MountedCenter + dir.RotatedBy(Main.rand.NextFloat(-HalfAngle, HalfAngle) * d / Range) * d;
				Lighting.AddLight(pos, 0.5f, 0.6f, 0.9f);
			}
			if (Main.rand.NextBool(2)) {
				float d = Main.rand.NextFloat(40f, Range);
				Dust.NewDustPerfect(owner.MountedCenter + dir.RotatedBy(Main.rand.NextFloat(-HalfAngle, HalfAngle)) * d, DustID.GlowingMushroom, dir * 0.5f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 origin = Main.player[Projectile.owner].MountedCenter;
			Vector2 to = targetHitbox.Center.ToVector2() - origin;
			float dist = to.Length();
			if (dist > Range + targetHitbox.Width / 2f) {
				return false;
			}
			float halfWidth = (float)Math.Atan2(targetHitbox.Width / 2f, Math.Max(dist, 1f));
			return Math.Abs(MathHelper.WrapAngle(to.ToRotation() - Projectile.ai[0])) <= HalfAngle + halfWidth;
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 origin = Main.player[Projectile.owner].MountedCenter;
			for (int k = -4; k <= 4; k++) {
				Vector2 end = origin + (Projectile.ai[0] + HalfAngle * k / 4f).ToRotationVector2() * Range;
				W5.DrawLine(origin, end, new Color(120, 170, 255, 0) * 0.08f, 22f);
			}
			return false;
		}
	}

	/// <summary>Hourglass of Sand grain.</summary>
	public class SandGrain : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 14f);
			if (Projectile.Center.Y > Projectile.ai[0]) {
				Projectile.tileCollide = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.localAI[1] = 1;

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 3; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand).noGravity = true;
			}
			// Grains that land (rather than hit something) pile up for the Hourglass's right-click.
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] == 0 && timeLeft > 0) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.sandPile = Math.Min(Wave6WeaponPlayer.SandPileMax, w.sandPile + 1);
			}
		}
	}

	/// <summary>Kindling Tome bolt. Burns; killing a burning enemy makes it explode and spread the fire.</summary>
	public class KindlingBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.1f);
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			bool wasBurning = target.onFire || target.onFire2 || target.onFire3;
			target.AddBuff(BuffID.OnFire, 300);
			if (wasBurning && target.life <= 0 && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage, 4f, Projectile.owner, W5Style.Fire, DamageClass.Magic, target.whoAmI);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 120, 100);
	}

	/// <summary>Bubble Prison shot. Traps non-boss enemies (the Bubbled debuff) and pops when it ends.</summary>
	public class PrisonBubble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.alpha = 60;
		}

		public override void AI() {
			Projectile.velocity *= 0.985f;
			Projectile.velocity.Y -= 0.02f;
			Projectile.scale = 0.9f + (float)Math.Sin(Projectile.timeLeft * 0.2f) * 0.05f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			bool trappable = !target.boss && target.knockBackResist > 0f && !NPCID.Sets.ShouldBeCountedAsBoss[target.type];
			// A second bubble on a trapped enemy pops it at once, three times as hard.
			int bubbled = target.FindBuffIndex(ModContent.BuffType<Bubbled>());
			if (bubbled >= 0) {
				target.GetGlobalNPC<Wave5NPC>().bubblePopDamage = 0;
				target.DelBuff(bubbled);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage * 3, 4f, Projectile.owner, W5Style.Water, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item96, target.Center);
				return;
			}
			if (trappable) {
				target.AddBuff(ModContent.BuffType<Bubbled>(), 120);
				target.GetGlobalNPC<Wave5NPC>().bubblePopDamage = Projectile.damage;
			}
			else {
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 70f, Projectile.damage, 2f, Projectile.owner, W5Style.Water, DamageClass.Magic);
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item54 with { Volume = 0.5f }, Projectile.Center);
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Blue).noGravity = true;
			}
		}
	}

	/// <summary>Stasis Shard zone: chills non-boss enemies inside and pulses ice shards.</summary>
	public class StasisZone : ModProjectile
	{
		public const float Radius = 120f;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.rotation += 0.03f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 180 - Projectile.timeLeft) / 15f);
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.8f);
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(Radius, Radius);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.IceTorch, -off * 0.01f, 100, default, 0.9f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile.ai[0]++;
			if (Projectile.ai[0] % 20 == 0) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && !npc.boss && Vector2.Distance(npc.Center, Projectile.Center) < Radius) {
						npc.AddBuff(ModContent.BuffType<Chilled>(), 60);
					}
				}
			}
			if (Projectile.ai[0] % 30 == 0) {
				for (int i = 0; i < 6; i++) {
					Vector2 v = (MathHelper.TwoPi * i / 6f + Projectile.ai[0] * 0.1f).ToRotationVector2() * 8f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<FriendlyIceShard>(),
						Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
				SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.4f }, Projectile.Center);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(220, 240, 255, 150) * Projectile.Opacity;
	}

	/// <summary>Recall Scepter bolt. ai[0] = 1 for the replayed copy.</summary>
	public class RecallBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.ai[0] == 1f ? new Color(170, 150, 255, 90) : new Color(230, 220, 255, 140), 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Inkwell pot: lobbed, shatters into a puddle.</summary>
	public class InkPot : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
			Projectile.rotation += 0.2f * Math.Sign(Projectile.velocity.X);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.5f }, Projectile.Center);
			for (int i = 0; i < 12; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -2f).noGravity = true;
			}
			if (Projectile.owner == Main.myPlayer) {
				Vector2 spot = Projectile.Center;
				if (WorldHelper.TryFindGround(spot.X, spot.Y, out float ground) && ground - spot.Y < 160f) {
					spot.Y = ground - 10f;
				}
				// A pot that lands on one of your puddles feeds it instead (up to three times): wider, stronger, refreshed.
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == Projectile.owner && p.ModProjectile is InkPuddle puddle && puddle.Stacks < 3
						&& Math.Abs(p.Center.X - spot.X) < p.width / 2f + 20f && Math.Abs(p.Center.Y - spot.Y) < 50f) {
						puddle.Feed(Projectile.damage / 2);
						return;
					}
				}
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero, ModContent.ProjectileType<InkPuddle>(), Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}

	public class InkPuddle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 110;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		/// <summary>ai[0] = times this puddle has been fed by another pot (0-3).</summary>
		public int Stacks => (int)Projectile.ai[0];

		public void Feed(int damage) {
			Projectile.ai[0]++;
			Projectile.damage += damage / 2;
			Projectile.timeLeft = 240;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item86, Projectile.Center);
		}

		public override void AI() {
			// Width follows the stack count on every client (ai[0] is synced).
			int want = 110 + Stacks * 50;
			if (Projectile.width != want) {
				Vector2 c = Projectile.Center;
				Projectile.width = want;
				Projectile.Center = c;
				Projectile.scale = want / 110f;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Inked>(), 90);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.2f) * Projectile.Opacity;
	}

	/// <summary>Nova Tome star: swells as it flies, then goes supernova.</summary>
	public class NovaStar : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 70;
		}

		/// <summary>ai[0] = 1 when this star was absorbed by another (no supernova); ai[1] = fused size bonus.</summary>
		public override void AI() {
			Projectile.scale = Math.Min(2f + Projectile.ai[1], Projectile.scale + 0.018f);
			Projectile.velocity *= 0.985f;
			Projectile.rotation += 0.1f;
			// Two of your novas that touch fuse into one bigger, longer-lived star.
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 0) {
				foreach (Projectile other in Main.ActiveProjectiles) {
					if (other.type == Type && other.owner == Projectile.owner && other.whoAmI > Projectile.whoAmI && other.ai[0] == 0
						&& Vector2.Distance(other.Center, Projectile.Center) < 12f * (Projectile.scale + other.scale)) {
						other.ai[0] = 1;
						other.netUpdate = true;
						other.Kill();
						Projectile.ai[1] = Math.Min(1.5f, Projectile.ai[1] + 0.5f);
						Projectile.scale = Math.Min(2f + Projectile.ai[1], Projectile.scale + other.scale * 0.5f);
						Projectile.damage += other.damage / 2;
						Projectile.timeLeft = Math.Max(Projectile.timeLeft, 40);
						Projectile.netUpdate = true;
						SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
						break;
					}
				}
			}
			Lighting.AddLight(Projectile.Center, 1f * Projectile.scale, 0.85f * Projectile.scale, 0.4f * Projectile.scale);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= Projectile.scale;

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f * Projectile.scale, (int)(Projectile.damage * Projectile.scale * 0.6f), 5f,
					Projectile.owner, W5Style.Star, DamageClass.Magic);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 245, 210, 150);
	}

	/// <summary>Gravity Well: a black hole that pulls in non-boss enemies and crushes everything inside.</summary>
	public class BlackHole : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.rotation -= 0.15f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 240 - Projectile.timeLeft) / 15f);
			W5Pull.PullNonBosses(Projectile.Center, 320f, 3.5f);
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(200f, 200f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.PurpleTorch, -off * 0.05f, 100, default, 1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>Shard Storm shard. Hangs on a ring, then flies through the centre (ai[0], ai[1]).</summary>
	public class StormShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/ParadoxShard";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 70;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.timeLeft <= 50 ? null : false;

		public override void AI() {
			Vector2 center = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 to = (center - Projectile.Center).SafeNormalize(Vector2.UnitY);
			if (Projectile.timeLeft > 50) {
				Projectile.velocity = Vector2.Zero;
				Projectile.rotation = to.ToRotation() + MathHelper.PiOver2;
				Projectile.Opacity = (70 - Projectile.timeLeft) / 20f;
			}
			else if (Projectile.timeLeft == 50) {
				Projectile.velocity = to * 18f;
				SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.3f }, Projectile.Center);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(230, 235, 255, 170) * Projectile.Opacity;
	}

	/// <summary>
	/// Ex Nihilo void. Swallows enemy projectiles that come within range (removed on the server, counted on the owner's client),
	/// then explodes, harder for each one it ate.
	/// </summary>
	public class NihilVoid : ModProjectile
	{
		public const float EatRadius = 170f;
		private readonly HashSet<int> eaten = new HashSet<int>();

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			Projectile.rotation += 0.08f;
			Projectile.scale = 1f + Math.Min(eaten.Count, 8) * 0.08f;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (!p.hostile || p.friendly || p.damage <= 0 || Vector2.Distance(p.Center, Projectile.Center) > EatRadius) {
					continue;
				}
				if (eaten.Add(p.identity)) {
					for (int i = 0; i < 6; i++) {
						Dust.NewDustPerfect(p.Center, DustID.PurpleTorch, (Projectile.Center - p.Center) * 0.05f, 100, default, 1.1f).noGravity = true;
					}
				}
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					p.Kill();
				}
			}
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(EatRadius, EatRadius);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.Shadowflame, -off * 0.04f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				float mult = 1f + Math.Min(eaten.Count, 8) * 0.5f;
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 140f + eaten.Count * 10f, (int)(Projectile.damage * mult), 6f, Projectile.owner, W5Style.Void, DamageClass.Magic);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
