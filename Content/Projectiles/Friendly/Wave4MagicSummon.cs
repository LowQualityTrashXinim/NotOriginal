using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	// ============================== MAGIC ==============================

	/// <summary>Morning Dew Wand drop: one in three hits heals the caster 1 life.</summary>
	public class DewDrop : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.05f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(3) && target.lifeMax > 5) {
				Main.player[Projectile.owner].Heal(1);
			}
		}
	}

	/// <summary>Dune Tome tornado: pulls non-boss enemies in (on the server, so it syncs) and grinds them.</summary>
	public class SandTornado : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 50;
			Projectile.height = 80;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			// Growth: ai[0] = distinct enemies ground so far (synced); the tornado widens and pulls harder.
			float grow = 1f + Math.Min(6f, Projectile.ai[0]) * 0.1f;
			if (Math.Abs(Projectile.scale - grow) > 0.01f) {
				Vector2 bottom = Projectile.Bottom;
				Projectile.scale = grow;
				Projectile.width = (int)(50 * grow);
				Projectile.height = (int)(80 * grow);
				Projectile.Bottom = bottom;
			}
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.boss || npc.friendly || npc.knockBackResist == 0f) {
						continue;
					}
					Vector2 to = Projectile.Center - npc.Center;
					if (to.Length() < 240f * Projectile.scale && to.Length() > 10f) {
						npc.velocity += to.SafeNormalize(Vector2.Zero) * 0.35f;
						npc.netUpdate = true;
					}
				}
			}
			if (++Projectile.frameCounter >= 4) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 0.85f;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(240, 220, 160), 0.4f) * Projectile.Opacity;

		private readonly System.Collections.Generic.HashSet<int> ground = new();

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer && ground.Add(target.whoAmI) && Projectile.ai[0] < 6) {
				Projectile.ai[0]++;
				Projectile.damage = (int)(Projectile.damage * 1.08f);
				Projectile.netUpdate = true;
			}
		}
	}

	/// <summary>Refraction Staff beam: very fast, bounces off walls up to 3 times, pierces 3 enemies.</summary>
	public class RefractionBeam : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/PrismBolt";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 24;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 600;
			Projectile.extraUpdates = 6;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 3) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y;
			}
			SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.3f, Pitch = 0.5f }, Projectile.Center);
			Projectile.damage = (int)(Projectile.damage * 1.25f);
			if (Projectile.owner == Main.myPlayer) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f, true);
				if (t != null) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f,
						ModContent.ProjectileType<FriendlyPrismBolt>(), Projectile.damage / 2, 1f, Projectile.owner, 0f, (int)Projectile.ai[0] % 3);
					p.DamageType = DamageClass.Magic;
				}
			}
			return false;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, Main.hslToRgb(Projectile.timeLeft * 0.01f % 1f, 0.8f, 0.6f).ToVector3() * 0.4f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.8f, 0.7f);
			c.A = 60;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.6f, 0.02f);
			return false;
		}
	}

	/// <summary>Soul Lantern: circles its owner for 5 seconds, firing soul bolts at enemies.</summary>
	public class SoulLanternProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 26;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.ai[0]++;
			float angle = Projectile.ai[0] * 0.05f;
			Projectile.Center = owner.Center + angle.ToRotationVector2() * 70f;
			Projectile.velocity = Vector2.Zero;
			if (Projectile.ai[0] % 30 == 0 && Projectile.owner == Main.myPlayer) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
				if (target != null) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f,
						ModContent.ProjectileType<SoulBolt>(), Projectile.damage, 1f, Projectile.owner);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 1f);
	}

	public class SoulBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 400f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f, 0.06f);
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Chain Codex bolt: on hit, jumps to the nearest other enemy. ai[0] = jumps so far, ai[1] = enemy to skip.</summary>
	public class ChainBolt : ModProjectile
	{
		public const int MaxJumps = 4;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 2;
			Projectile.tileCollide = false;
		}

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[1] && Projectile.ai[0] > 0 ? false : null;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (Projectile.ai[0] >= MaxJumps) {
				Detonate(target);
				return;
			}
			NPC next = null;
			float best = 450f;
			foreach (NPC npc in Main.ActiveNPCs) {
				float d = Vector2.Distance(npc.Center, target.Center);
				if (npc.whoAmI != target.whoAmI && npc.CanBeChasedBy() && d < best) {
					best = d;
					next = npc;
				}
			}
			if (next == null) {
				Detonate(target);
			}
			if (next != null) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * 12f, Type,
					(int)(Projectile.damage * 0.85f), 0f, Projectile.owner, Projectile.ai[0] + 1, target.whoAmI);
			}
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 230, 255, 60), 0.6f, 0.08f);
			return false;
		}

		/// <summary>The last link of a chain bursts; the longer the chain, the bigger the burst.</summary>
		private void Detonate(NPC target) {
			float links = Projectile.ai[0] + 1;
			W5.Burst(Projectile.GetSource_FromThis(), target.Center, 50f + links * 15f, (int)(Projectile.damage * (0.5f + links * 0.4f)), 2f, Projectile.owner, W5Style.Electric, DamageClass.Magic);
		}
	}

	/// <summary>Bloom Sceptre bud: swells at the cursor, then bursts into eight homing petals.</summary>
	public class BloomBud : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.scale = 0.6f + (50 - Projectile.timeLeft) / 50f * 0.6f;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int petals = 8 + (int)Projectile.ai[0] * 4;
			for (int i = 0; i < petals; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / petals).ToRotationVector2() * 7f,
					ModContent.ProjectileType<Petal>(), (int)(Projectile.damage * 0.6f), 1f, Projectile.owner);
			}
		}

		/// <summary>ai[0] = times this bud has been fed by another cast (up to 2); each adds four petals and resets its growth.</summary>
		public bool Feed() {
			if (Projectile.ai[0] >= 2) {
				return false;
			}
			Projectile.ai[0]++;
			Projectile.timeLeft = 50;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.4f }, Projectile.Center);
			return true;
		}
	}

	public class Petal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 12) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f, 0.08f);
				}
			}
			else {
				Projectile.velocity *= 0.93f;
			}
			Projectile.rotation += 0.2f;
		}
	}

	/// <summary>Aria note: adds a verse to the enemy; the fourth verse detonates.</summary>
	public class AriaNote : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/SonicNote";
		public const int VersesToDetonate = 4;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation = (float)System.Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.6f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			var verses = target.GetGlobalNPC<Wave4NPC>();
			verses.ariaVerses++;
			CombatText.NewText(target.getRect(), new Color(255, 190, 240), new string('♪', verses.ariaVerses), false, true);
			if (verses.ariaVerses >= VersesToDetonate) {
				verses.ariaVerses = 0;
				SoundEngine.PlaySound(SoundID.Item62 with { Pitch = 0.4f }, target.Center);
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ReverbShockwave>(),
					Projectile.damage * 3, 4f, Projectile.owner);
				p.DamageType = DamageClass.Magic;
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 190, 240);
	}

	// ============================== SUMMON ==============================

	/// <summary>Pinecone Sentry: a little tree that lobs pinecones at enemies.</summary>
	public class PineSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 44;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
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
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (target != null && Projectile.ai[0] >= 50) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					// Lob: reach the target in ~40 ticks under 0.3 gravity.
					Vector2 from = Projectile.Top;
					Vector2 d = target.Center - from;
					Vector2 vel = new Vector2(d.X / 40f, d.Y / 40f - 0.5f * 0.3f * 40f);
					bool cluster = ++Projectile.localAI[1] % 5 == 0;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, vel, ModContent.ProjectileType<Pinecone>(), cluster ? Projectile.damage * 2 : Projectile.damage, 2f,
						Projectile.owner, cluster ? 1 : 0);
				}
			}
		}
	}

	public class Pinecone : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.3f;
			Projectile.rotation += 0.2f;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 1.5f;
			}
		}

		public override void OnKill(int timeLeft) {
			// A cluster cone (ai[0] = 1) bursts into four small cones.
			if (Projectile.ai[0] == 1 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-3f + i * 2f, -5f), Type, Projectile.damage / 3, 1f, Projectile.owner);
					p.scale = 0.8f;
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.WoodFurniture);
			}
		}
	}

	/// <summary>Scarab Staff minion: a scarab that charges through enemies.</summary>
	public class ScarabMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ScarabBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 40f, 26f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 14f : 7f, 18f);
			}
			else if (Projectile.ai[1] % 50 < 20) {
				MoveTowards(target.Center, 13f, 5f);
			}
			else {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 120f, 9f, 14f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.frame = (int)(Projectile.ai[1] / 4) % 2;
		}
	}

	public class PrismWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<PrismTag>();
		protected override Color LineColor => Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.7f, 0.75f);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 18;
			Projectile.WhipSettings.RangeMultiplier = 1.1f;
		}
	}

	public class SunfireWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<SunfireTag>();
		protected override Color LineColor => new Color(255, 170, 60);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 22;
			Projectile.WhipSettings.RangeMultiplier = 1.35f;
		}
	}

	/// <summary>Gyro Drone: orbits its owner and fires lasers.</summary>
	public class GyroDrone : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<GyroDroneBuff>();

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
			Projectile.ai[0]++;
			float angle = Projectile.ai[0] * 0.04f + Projectile.minionPos * 1.1f;
			Vector2 spot = owner.Center + angle.ToRotationVector2() * new Vector2(90f, 50f) + new Vector2(0, -40f);
			MoveTowards(spot, 16f, 8f);
			NPC target = FindTarget(owner, 750f);
			if (target != null && Projectile.ai[0] % 25 == 0 && Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f,
					ModContent.ProjectileType<DroneLaser>(), Projectile.damage, 1f, Projectile.owner);
				SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.3f }, Projectile.Center);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 3) % 2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.2f, 0.2f);
		}
	}

	public class DroneLaser : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/AstrolabeShot";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionShot[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 110, 110);
	}

	/// <summary>Mandrake sentry: every 2 seconds, if enemies are near, it screams a shockwave that dazes non-bosses.</summary>
	public class MandrakeSentry : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 34;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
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
			if (Projectile.ai[0] >= 120 && TargetingHelper.ClosestTarget(Projectile.Center, 280f) != null) {
				Projectile.ai[0] = 0;
				SoundEngine.PlaySound(SoundID.NPCHit30 with { Pitch = 0.6f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 3f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
					foreach (NPC npc in Main.ActiveNPCs) {
						if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, Projectile.Center) < 280f) {
							npc.AddBuff(ModContent.BuffType<Dazed>(), 90);
						}
					}
				}
			}
		}
	}

	/// <summary>Echo Legion knight: dashes at whatever its owner last hit, otherwise at the nearest enemy.</summary>
	public class EchoKnight : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<EchoKnightBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 34;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = owner.GetModPlayer<WeaponStatePlayer>().RecentTarget ?? FindTarget(owner, 900f);
			Projectile.ai[1]++;
			if (target == null) {
				Projectile.ai[0] = 0;
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 18f : 8f, 16f);
			}
			else if (Projectile.ai[0] == 0) {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 140f, 18f, 8f);
				if (Projectile.ai[1] > 18) {
					Projectile.ai[0] = 1;
					Projectile.ai[1] = 0;
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 26f;
					Projectile.netUpdate = true;
				}
			}
			else if (Projectile.ai[1] > 14) {
				Projectile.ai[0] = 0;
				Projectile.ai[1] = 0;
				Projectile.velocity *= 0.3f;
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.55f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 210, 255, 160), Projectile.ai[0] == 1 ? 0.5f : 0.15f, 0.06f);
			return false;
		}
	}

	/// <summary>First Summoning minion: every 5 seconds it takes the form of an earlier mod minion and fights like it.</summary>
	public class OriginMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<OriginMinionBuff>();
		private int Mode => (int)(Projectile.ai[2] / 300) % 4;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4; // one frame per form
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override bool MinionContactDamage() => Mode == 2;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Projectile.ai[2]++;
			Projectile.ai[1]++;
			Projectile.frame = Mode;
			Vector2 idle = IdlePosition(owner, 60f, 34f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 900f);
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 18f : 8f, 16f);
				return;
			}
			if (Mode == 2) {
				// Mirror shard form: dash through.
				if (Projectile.ai[1] % 40 < 16) {
					MoveTowards(target.Center, 24f, 4f);
				}
				else {
					MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 150f, 16f, 10f);
				}
				return;
			}
			MoveTowards(target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -180 : 180, -100), 14f, 14f);
			int interval = Mode == 3 ? 20 : 30;
			if (Projectile.ai[1] % interval == 0 && Projectile.owner == Main.myPlayer) {
				int type = Mode switch {
					0 => ModContent.ProjectileType<SproutSeed>(),
					1 => ModContent.ProjectileType<FriendlySpore>(),
					_ => ModContent.ProjectileType<SonicNote>(),
				};
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center,
					(target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f, type, Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
