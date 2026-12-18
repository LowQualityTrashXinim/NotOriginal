using System;
using System.Collections.Generic;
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
using NotOriginal.Content.Items.Weapons;
using NotOriginal.Content.Projectiles.Hostile;

// Weapon rework, batch 2: own projectiles and mechanics for the 26 wave 6 magic and summon weapons.
namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Small shared draw/size helpers for this batch.</summary>
	internal static class R2
	{
		public static void Glow(Projectile p, Color c, float scale = 1f) {
			Texture2D tex = TextureAssets.Projectile[p.type].Value;
			int frames = Main.projFrames[p.type];
			Rectangle src = tex.Frame(1, frames, 0, p.frame);
			Vector2 pos = p.Center - Main.screenPosition + new Vector2(0, p.gfxOffY);
			Main.EntitySpriteDraw(tex, pos, src, c with { A = 0 } * 0.5f * p.Opacity, p.rotation, src.Size() / 2f, p.scale * scale * 1.25f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, src, Color.White * p.Opacity, p.rotation, src.Size() / 2f, p.scale * scale, SpriteEffects.None, 0);
		}

		public static Projectile Spawn(Projectile from, Vector2 at, Vector2 vel, int type, int damage, float kb = 0f, float ai0 = 0, float ai1 = 0, float ai2 = 0) {
			Projectile p = Projectile.NewProjectileDirect(from.GetSource_FromThis(), at, vel, type, damage, kb, from.owner, ai0, ai1, ai2);
			p.DamageType = from.DamageType;
			return p;
		}

		/// <summary>Kill the oldest of this owner's projectiles of a type when there are already <paramref name="max"/>.</summary>
		public static void Cap(int owner, int type, int max) {
			Projectile oldest = null;
			int n = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == owner) {
					n++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (n >= max) {
				oldest?.Kill();
			}
		}
	}

	// ================================================================== magic
	/// <summary>Geode Wand crystal. Hits an enemy: shatters into four shards. Hits a wall: embeds as a cluster that shoots shards for 5 s (up to 3).</summary>
	public class GeodeCrystal : ModProjectile
	{
		private bool Embedded => Projectile.ai[0] == 1;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override bool? CanDamage() => Embedded ? false : null;

		public override void AI() {
			if (Embedded) {
				Projectile.velocity = Vector2.Zero;
				Lighting.AddLight(Projectile.Center, 0.4f, 0.2f, 0.6f);
				if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 40 == 0) {
					NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 380f, true);
					if (t != null) {
						R2.Spawn(Projectile, Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 10f, ModContent.ProjectileType<GeodeShard>(), Projectile.damage / 2);
					}
				}
				return;
			}
			Projectile.rotation += 0.2f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.owner == Main.myPlayer) {
				R2.Cap(Projectile.owner, Type, 4); // 3 embedded + this one
			}
			Projectile.ai[0] = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.position += oldVelocity.SafeNormalize(Vector2.Zero) * 4f;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f }, Projectile.Center);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					R2.Spawn(Projectile, Projectile.Center, (i * MathHelper.PiOver2 + 0.4f).ToRotationVector2() * 8f, ModContent.ProjectileType<GeodeShard>(), Projectile.damage / 2);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemAmethyst);
			}
		}
	}

	public class GeodeShard : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (++Projectile.localAI[0] > 8) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f, 0.08f);
				}
			}
		}
	}

	/// <summary>Wisp Lantern: held while channeling. Gathers a wisp around the cursor every 18 ticks (mana each), up to 5; release sends them all.</summary>
	public class LanternChannel : ChargeHeld
	{
		protected override int MaxCharge => 90;

		protected override void ChargeEffects(Player owner, Vector2 aim, float charge) {
			if (Projectile.owner != Main.myPlayer || Projectile.localAI[0] % 18 != 0) {
				return;
			}
			int wisp = ModContent.ProjectileType<LanternWisp>();
			int waiting = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == wisp && p.owner == owner.whoAmI && p.ai[0] == 0) {
					waiting++;
				}
			}
			if (waiting < 5 && owner.CheckMana(owner.HeldItem, 4, true)) {
				owner.manaRegenDelay = (int)owner.maxRegenDelay;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Main.MouseWorld, Vector2.Zero, wisp, Projectile.damage, 0f, owner.whoAmI, 0, waiting);
				SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.5f, Pitch = 0.2f * waiting }, Main.MouseWorld);
			}
		}

		protected override void Release(Player owner, Vector2 aim, float charge) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == ModContent.ProjectileType<LanternWisp>() && p.owner == owner.whoAmI && p.ai[0] == 0) {
					p.ai[0] = 1;
					p.netUpdate = true;
				}
			}
		}
	}

	/// <summary>A wisp that circles the cursor (ai[0] = 0, ai[1] = slot) until released (ai[0] = 1), then hunts.</summary>
	public class LanternWisp : ModProjectile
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
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1 ? null : false;

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
			if (Projectile.ai[0] == 0) {
				if (Projectile.owner == Main.myPlayer) {
					float a = Main.GlobalTimeWrappedHourly * 4f + Projectile.ai[1] * MathHelper.TwoPi / 5f;
					Vector2 want = Main.MouseWorld + a.ToRotationVector2() * 40f;
					Projectile.velocity = (want - Projectile.Center) * 0.3f;
					if (Main.GameUpdateCount % 10 == 0) {
						Projectile.netUpdate = true;
					}
				}
				Projectile.timeLeft = Math.Max(Projectile.timeLeft, 200);
				Player owner = Main.player[Projectile.owner];
				if (!owner.channel && Projectile.localAI[1]++ > 30) {
					Projectile.ai[0] = 1; // released by some other path (e.g. the lantern was swapped away)
				}
				return;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.1f);
			}
			else if (Projectile.velocity.LengthSquared() < 4f) {
				Projectile.velocity = Main.rand.NextVector2CircularEdge(4f, 4f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(180, 255, 235, 120), 0.5f, 0.08f);
			return false;
		}
	}

	/// <summary>Wildgrowth Tome: a vine that crawls along the ground, planting a bloom every 70 px (three in all).</summary>
	public class GrowthVine : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 80;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 10f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1; // the sprite faces right
			Projectile.localAI[0] += Math.Abs(Projectile.velocity.X);
			if (Projectile.localAI[0] >= 70f) {
				Projectile.localAI[0] = 0f;
				if (Projectile.owner == Main.myPlayer && Projectile.ai[0]++ < 3) {
					R2.Spawn(Projectile, Projectile.Bottom - new Vector2(0, 12), Vector2.Zero, ModContent.ProjectileType<VineBloom>(), Projectile.damage * 2, 3f);
				}
			}
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 4), Projectile.width, 4, DustID.Grass, 0, -1f);
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				Projectile.velocity.Y = -4f; // climb over small steps
				Projectile.velocity.X = oldVelocity.X;
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}

	/// <summary>A bloom that bursts when an enemy comes near (or after 8 s).</summary>
	public class VineBloom : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 480;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.scale = Math.Min(1f, ++Projectile.localAI[0] / 15f);
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.5f);
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] > 20 && TargetingHelper.ClosestTarget(Projectile.Center, 70f) != null) {
				Projectile.Kill();
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 80f, Projectile.damage, 4f, Projectile.owner, W5Style.Petal, DamageClass.Magic);
			}
		}
	}

	/// <summary>Feint Tome blade: hovers around the cursor (ai[0] = 0, ai[1] = slot) until the right-click launches it (ai[0] = 1).</summary>
	public class FeintBlade : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1 ? null : false;

		public override void AI() {
			if (Projectile.ai[0] == 0) {
				if (Projectile.owner == Main.myPlayer) {
					float a = Projectile.ai[1] * MathHelper.TwoPi / 6f + Main.GlobalTimeWrappedHourly * 1.5f;
					Vector2 want = Main.MouseWorld + a.ToRotationVector2() * 70f;
					Projectile.velocity = (want - Projectile.Center) * 0.2f;
					if (Main.GameUpdateCount % 10 == 0) {
						Projectile.netUpdate = true;
					}
				}
				Projectile.rotation = (Main.MouseWorld - Projectile.Center).ToRotation() + MathHelper.PiOver2;
				return;
			}
			if (Projectile.timeLeft > 60) {
				Projectile.timeLeft = 60;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(210, 220, 255, 160), Projectile.ai[0] == 1 ? 0.6f : 0.1f, 0.06f);
			return false;
		}
	}

	/// <summary>Chrono Spark bolt: flies out for 30 ticks, then rewinds back along its own path at double damage.</summary>
	public class ChronoBolt : ModProjectile
	{
		private readonly List<Vector2> path = new();

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 62;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private bool Rewinding => Projectile.localAI[0] >= 30;

		public override bool ShouldUpdatePosition() => !Rewinding;

		public override void AI() {
			Projectile.localAI[0]++;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.15f);
			if (!Rewinding) {
				path.Add(Projectile.Center);
				return;
			}
			if (Projectile.localAI[0] == 30) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f, Volume = 0.6f }, Projectile.Center);
				for (int i = 0; i < Projectile.localNPCImmunity.Length; i++) {
					Projectile.localNPCImmunity[i] = 0; // may hit the same enemies again on the way back
				}
			}
			if (path.Count == 0) {
				Projectile.Kill();
				return;
			}
			Vector2 next = path[^1];
			path.RemoveAt(path.Count - 1);
			Projectile.velocity = next - Projectile.Center;
			Projectile.Center = next;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Rewinding) {
				modifiers.SourceDamage *= 2f;
				target.AddBuff(BuffID.Slow, 120);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Rewinding ? new Color(150, 220, 255, 120) : new Color(255, 210, 120, 120);
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Bloomheart petal: heals 1 life on hit; at full life it stores overgrowth instead (see Wave6WeaponPlayer).</summary>
	public class HeartPetal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.35f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner != Main.myPlayer || target.lifeMax <= 5 || target.friendly) {
				return;
			}
			if (owner.statLife < owner.statLifeMax2) {
				owner.statLife++;
				owner.HealEffect(1);
			}
			else {
				Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
				w.overgrowth = Math.Min(Wave6WeaponPlayer.OvergrowthMax, w.overgrowth + 1);
			}
		}
	}

	/// <summary>Bloomheart's right-click: a burst of stored overgrowth.</summary>
	public class BloomBurst : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 200;
			Projectile.height = 200;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Projectile.timeLeft > 24 ? null : false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item105, Projectile.Center);
				for (int i = 0; i < 30; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Main.rand.NextVector2CircularEdge(8f, 8f), 100, default, 1.5f).noGravity = true;
				}
			}
			Projectile.rotation += 0.05f;
			Projectile.Opacity = Projectile.timeLeft / 30f;
			Projectile.scale = 0.5f + (30 - Projectile.timeLeft) / 30f * 0.6f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 150, 200));
			return false;
		}
	}

	/// <summary>Book of the Dead: a bandaged hand that bursts from the ground. Enemies it kills rise as mummies that fight for you.</summary>
	public class TombHand : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 40;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.86f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 10f);
			if (Projectile.localAI[0]++ == 0) {
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, 10, DustID.Sand, 0, -3f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life > 0 || Projectile.owner != Main.myPlayer || target.lifeMax <= 5) {
				return;
			}
			R2.Cap(Projectile.owner, ModContent.ProjectileType<RisenMummy>(), 3);
			R2.Spawn(Projectile, target.Center, new Vector2(0, -3f), ModContent.ProjectileType<RisenMummy>(), Projectile.damage / 2, 3f);
		}
	}

	/// <summary>A risen mummy: walks after enemies for 8 s, clawing what it touches.</summary>
	public class RisenMummy : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 480;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f && Projectile.velocity.Y == 0f) {
				Projectile.velocity.Y = -6f; // hop over obstacles
			}
			return false;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
			float want = t == null ? 0f : Math.Sign(t.Center.X - Projectile.Center.X) * 3.5f;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, want, 0.1f);
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 10f);
			if (Projectile.velocity.X != 0) {
				Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? -1 : 1;
			}
			if (Math.Abs(Projectile.velocity.X) > 0.5f && ++Projectile.frameCounter > 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Rectangle src = tex.Frame(1, 3, 0, Projectile.frame);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), src, lightColor * Projectile.Opacity * 0.9f, 0f, src.Size() / 2f, 1f,
				Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>
	/// Duskflare Tome flare. ai[0] = 0 for a dawn flare (gold), 1 for a dusk flare (violet); casts alternate.
	/// An enemy struck by both within 2 s is eclipsed: a heavy extra hit.
	/// </summary>
	public class DuskFlare : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		private bool Dusk => Projectile.ai[0] == 1;

		public override void AI() {
			Projectile.frame = Dusk ? 1 : 0;
			Projectile.rotation += 0.2f;
			if (Dusk) {
				Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.9f);
			}
			else {
				Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.4f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (Dusk) {
				r.duskMark = 120;
			}
			else {
				r.dawnMark = 120;
			}
			if (r.duskMark > 0 && r.dawnMark > 0) {
				r.duskMark = r.dawnMark = 0;
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage * 3, 5f, Projectile.owner, W5Style.Void, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item74, target.Center);
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (Dusk) {
				for (int i = 0; i < 2; i++) {
					R2.Spawn(Projectile, Projectile.Center, Main.rand.NextVector2CircularEdge(5f, 5f), ModContent.ProjectileType<DuskMoth>(), Projectile.damage / 3);
				}
			}
			else {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 2f, Projectile.owner, W5Style.Light, DamageClass.Magic);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Dusk ? new Color(200, 150, 255, 120) : new Color(255, 220, 140, 120);
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.5f, 0.1f);
			return false;
		}
	}

	public class DuskMoth : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			if (++Projectile.frameCounter > 4) {
				Projectile.frameCounter = 0;
				Projectile.frame ^= 1;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null && Projectile.timeLeft < 140) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.06f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.25f, 0.7f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				target.GetGlobalNPC<ReworkNPC>().duskMark = 120;
			}
		}
	}

	/// <summary>Atlas of Elsewhere portal (right-click; up to two). Bolts that enter one leave the other, aimed at the nearest enemy, empowered.</summary>
	public class AtlasPortal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 1200;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.08f;
			Projectile.scale = Math.Min(1f, ++Projectile.localAI[0] / 12f);
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.9f);
		}

		/// <summary>The owner's other portal, if any.</summary>
		public Projectile Partner() {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == Type && p.owner == Projectile.owner && p.whoAmI != Projectile.whoAmI) {
					return p;
				}
			}
			return null;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(120, 180, 255));
			return false;
		}
	}

	/// <summary>Atlas bolt. ai[0] = 1 once it has passed through a portal (only once; +60% damage).</summary>
	public class AtlasBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation += 0.3f;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 1f);
			if (Projectile.ai[0] == 1 || Projectile.owner != Main.myPlayer) {
				return;
			}
			int portal = ModContent.ProjectileType<AtlasPortal>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == portal && p.owner == Projectile.owner && Vector2.Distance(p.Center, Projectile.Center) < 24f && p.ModProjectile is AtlasPortal a) {
					Projectile exit = a.Partner();
					if (exit == null) {
						return;
					}
					Projectile.Center = exit.Center;
					NPC t = TargetingHelper.ClosestTarget(exit.Center, 900f);
					float speed = Projectile.velocity.Length();
					Projectile.velocity = t != null ? (t.Center - exit.Center).SafeNormalize(Vector2.UnitX) * speed : Projectile.velocity;
					Projectile.damage = (int)(Projectile.damage * 1.6f);
					Projectile.ai[0] = 1;
					Projectile.timeLeft = 120;
					Projectile.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.5f }, exit.Center);
					return;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.ai[0] == 1 ? new Color(255, 240, 180, 140) : new Color(170, 210, 255, 140), 0.5f, 0.08f);
			return false;
		}
	}

	/// <summary>
	/// Scripture of Silence sigil. Casting on an existing sigil adds a verse (ai[0], up to 5) instead of writing a new one.
	/// The sigil goes off 1.5 s after its last verse; each verse widens and strengthens it.
	/// </summary>
	public class ScriptureSigil : ModProjectile
	{
		public const int Fuse = 90;

		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Fuse;
		}

		public override bool ShouldUpdatePosition() => false;

		public int Verses => (int)Projectile.ai[0] + 1;

		public void AddVerse() {
			if (Verses >= 5) {
				return;
			}
			Projectile.ai[0]++;
			Projectile.timeLeft = Fuse;
			Projectile.netUpdate = true;
		}

		public override void AI() {
			Projectile.rotation += 0.02f * Verses;
			Projectile.scale = 0.7f + Verses * 0.15f;
			Lighting.AddLight(Projectile.Center, 0.9f, 0.85f, 0.6f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(40f * Projectile.scale, 40f * Projectile.scale), DustID.GoldFlame, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				float mult = 1f + (Verses - 1) * 0.6f;
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f + Verses * 30f, (int)(Projectile.damage * mult), 5f, Projectile.owner, W5Style.Light, DamageClass.Magic);
				if (Verses >= 5) {
					W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0, 900f), Projectile.Center + new Vector2(0, 200f), Projectile.damage * 2, Projectile.owner,
						W5Style.Light, DamageClass.Magic, 30);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float pulse = 1f + (Projectile.timeLeft < 30 ? (30 - Projectile.timeLeft) / 60f : 0f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 245, 200, 0) * 0.9f, Projectile.rotation, tex.Size() / 2f,
				Projectile.scale * pulse, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Twigsnap twig. Hits an enemy: snaps in two. Lands on the ground: becomes a snare that snaps at the first enemy to cross it.</summary>
	public class SnapTwig : ModProjectile
	{
		private bool Snare => Projectile.ai[0] == 1;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override bool? CanDamage() => Snare ? false : null;

		public override void AI() {
			if (Snare) {
				Projectile.velocity = Vector2.Zero;
				if (Projectile.owner == Main.myPlayer && TargetingHelper.ClosestTarget(Projectile.Center, 30f) != null) {
					Projectile.Kill();
				}
				return;
			}
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 12f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Snare) {
				return false;
			}
			if (Projectile.owner == Main.myPlayer) {
				R2.Cap(Projectile.owner, Type, 7);
			}
			Projectile.ai[0] = 1;
			Projectile.timeLeft = 900;
			Projectile.rotation = MathHelper.PiOver2;
			Projectile.netUpdate = true;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				for (int i = -1; i <= 1; i += 2) {
					Projectile p = R2.Spawn(Projectile, Projectile.Center, Projectile.velocity.RotatedBy(i * 0.5f) * 0.7f, Type, Projectile.damage / 2);
					p.timeLeft = 30;
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (Snare && Projectile.owner == Main.myPlayer && timeLeft > 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 40f, Projectile.damage * 2, 4f, Projectile.owner, W5Style.Leaf, DamageClass.Magic);
			}
			SoundEngine.PlaySound(SoundID.Dig with { Pitch = 0.6f, Volume = 0.5f }, Projectile.Center);
		}
	}

	/// <summary>Phantom Quill: passes through walls; half a second after it ends, the line it wrote strikes along its whole length.</summary>
	public class PhantomQuillBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
		}

		public override void OnSpawn(IEntitySource source) => Projectile.localAI[1] = 1;

		public override void AI() {
			if (Projectile.localAI[1] == 1) {
				Projectile.localAI[1] = 0;
				Projectile.ai[1] = Projectile.Center.X;
				Projectile.ai[2] = Projectile.Center.Y;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Wraith, Vector2.Zero, 150, default, 1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Confused, 60);

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				Vector2 start = new(Projectile.ai[1], Projectile.ai[2]);
				Projectile p = R2.Spawn(Projectile, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<DelayedLine>(), Projectile.damage, 0f, start.X, start.Y, 30);
				p.DamageType = DamageClass.Magic;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(150, 120, 220, 150), 0.6f, 0.08f);
			return false;
		}
	}

	/// <summary>Waits ai[2] ticks while showing a faint ink line from (ai[0], ai[1]) to its position, then strikes along it with a beam.</summary>
	public class DelayedLine : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetDefaults() {
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Vector2 start = new(Projectile.ai[0], Projectile.ai[1]);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Vector2.Lerp(start, Projectile.Center, Main.rand.NextFloat()), DustID.Wraith, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
			if (++Projectile.localAI[0] >= Projectile.ai[2]) {
				if (Projectile.owner == Main.myPlayer) {
					W5.Beam(Projectile.GetSource_FromThis(), start, Projectile.Center, Projectile.damage, Projectile.owner, W5Style.Ink, Projectile.DamageType, 14);
				}
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>Sunstaff: hold to grow a sun at the staff's tip (mana drains while it grows), release to fling it. Bigger suns hit harder and wider.</summary>
	public class HeldSun : ModProjectile
	{
		private float Growth => Projectile.ai[0];
		private bool Flung => Projectile.ai[1] == 1;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool? CanDamage() => Flung ? null : false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.05f;
			Projectile.scale = 0.6f + Growth * 1.4f;
			Lighting.AddLight(Projectile.Center, 1f * Projectile.scale, 0.85f * Projectile.scale, 0.4f * Projectile.scale);
			if (Flung) {
				if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 20 == 0) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 50f + Growth * 90f, (int)(Projectile.damage * (0.4f + Growth)), 2f, Projectile.owner, W5Style.Light, DamageClass.Magic);
				}
				return;
			}
			if (!owner.active || owner.dead || owner.noItems || owner.CCed) {
				Projectile.Kill();
				return;
			}
			Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			if (Projectile.owner == Main.myPlayer) {
				Vector2 now = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
				if (Vector2.Distance(now, aim) > 0.05f) {
					Projectile.velocity = now;
					Projectile.netUpdate = true;
				}
				aim = now;
			}
			Projectile.Center = owner.MountedCenter + aim * (34f + Growth * 20f);
			owner.ChangeDir(aim.X > 0 ? 1 : -1);
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.itemRotation = MathF.Atan2(aim.Y * owner.direction, aim.X * owner.direction);
			if (owner.channel) {
				Projectile.timeLeft = 2;
				if (Projectile.owner == Main.myPlayer && Growth < 1f && Main.GameUpdateCount % 6 == 0) {
					if (owner.CheckMana(owner.HeldItem, 3, true)) {
						owner.manaRegenDelay = (int)owner.maxRegenDelay;
						Projectile.ai[0] = Math.Min(1f, Growth + 0.05f);
						Projectile.netUpdate = true;
					}
				}
				return;
			}
			// Released.
			Projectile.ai[1] = 1;
			Projectile.velocity = aim * 7f;
			Projectile.timeLeft = 150;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);
		}

		public override bool ShouldUpdatePosition() => Flung;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 210, 120));
			return false;
		}
	}

	// ================================================================== summon: minions
	/// <summary>Burrowling Staff: a mole that waits underground and bursts up beneath enemies, flinging dirt clods.</summary>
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
				if (Projectile.owner == Main.myPlayer) {
					for (int i = -1; i <= 1; i++) {
						R2.Spawn(Projectile, Projectile.Center, new Vector2(i * 3f, -7f), ModContent.ProjectileType<DirtClod>(), Projectile.damage / 2, 2f);
					}
				}
			}
			else {
				Projectile.velocity.Y += 0.35f;
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.spriteDirection = owner.direction;
		}
	}

	public class DirtClod : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 3; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt);
			}
		}
	}

	/// <summary>Mossling: a poisonous chomper. Every fourth bite spits a moss glob that roots its target (heavy slow).</summary>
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

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 120);
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 4 == 0) {
				R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 8f, ModContent.ProjectileType<MossGlob>(), Projectile.damage, 0f);
			}
		}
	}

	public class MossGlob : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() => Projectile.rotation += 0.1f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Slow, 180);
			target.AddBuff(BuffID.Poisoned, 240);
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(target.position, target.width, target.height, DustID.Grass);
			}
		}
	}

	/// <summary>Squire: charges with a lance. When you hit an enemy yourself, your squires rally: they all charge that enemy at once, harder.</summary>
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
			Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
			NPC rally = w.squireRallyTime > 0 && Main.npc[w.squireRallyTarget].CanBeChasedBy() ? Main.npc[w.squireRallyTarget] : null;
			NPC target = rally ?? FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 9f, 15f);
			}
			else if (rally != null || Projectile.ai[1] % 60 < 20) {
				MoveTowards(target.Center, rally != null ? 20f : 17f, 3f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 20 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 6f, ModContent.ProjectileType<SquireLance>(),
						rally != null ? (int)(Projectile.damage * 1.5f) : Projectile.damage, 3f, Projectile.whoAmI);
				}
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.Center.X < target.Center.X ? -1 : 1) * 160f, -40f), 10f, 12f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			if (rally != null && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}

	/// <summary>A short lance thrust that follows its squire (ai[0] = squire index) for a moment.</summary>
	public class SquireLance : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 12;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile squire = Main.projectile[(int)Projectile.ai[0]];
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			float reach = 18f + (12 - Projectile.timeLeft) * 2f;
			Projectile.Center = (squire.active ? squire.Center : Projectile.Center) + dir * reach;
			Projectile.rotation = dir.ToRotation();
			Projectile.Opacity = Projectile.timeLeft / 12f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(220, 230, 255));
			return false;
		}
	}

	/// <summary>Mothlight moth: every 3 s it changes between a sun moth (sheds scales at its target) and an eclipse moth (dives through it).</summary>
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
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		private bool Eclipse => (Projectile.ai[1] + Projectile.minionPos * 90) % 360 >= 180;

		public override bool MinionContactDamage() => Eclipse;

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
			else if (Eclipse) {
				MoveTowards(target.Center + (Projectile.ai[1] * 0.1f).ToRotationVector2() * 30f, 16f, 6f);
			}
			else {
				MoveTowards(target.Center + (Projectile.ai[1] * 0.04f + Projectile.minionPos).ToRotationVector2() * 160f, 12f, 12f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 24 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f, ModContent.ProjectileType<MothScale>(), Projectile.damage, 1f);
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 5) % 2;
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, Eclipse ? new Vector3(0.4f, 0.2f, 0.7f) : new Vector3(0.8f, 0.6f, 0.3f));
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 120);

		public override Color? GetAlpha(Color lightColor) => Eclipse ? Color.Lerp(lightColor, new Color(150, 110, 230), 0.5f) : Color.Lerp(lightColor, new Color(255, 220, 150), 0.4f);
	}

	public class MothScale : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 80;
		}

		public override void AI() {
			Projectile.rotation += 0.25f;
			Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.2f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);
	}

	/// <summary>
	/// Choir angel: sings a note at its target every 40 ticks. Every 3 s all your angels sing together:
	/// a hymn ring around the target that grows with the size of the choir.
	/// </summary>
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
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 9f, ModContent.ProjectileType<ChoirNote>(), Projectile.damage, 1f);
				}
				// The hymn: led by the first angel (minionPos 0) on the shared beat.
				if (Projectile.owner == Main.myPlayer && Projectile.minionPos == 0 && Main.GameUpdateCount % 180 == 0) {
					int choir = owner.ownedProjectileCounts[Type];
					R2.Spawn(Projectile, target.Center, Vector2.Zero, ModContent.ProjectileType<HymnRing>(), Projectile.damage * (1 + choir / 2), 3f, 60f + choir * 25f);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f }, target.Center);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.8f, 0.75f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.7f);
	}

	public class ChoirNote : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f, 0.08f);
			}
			Projectile.rotation = (float)Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 245, 200));
			return false;
		}
	}

	/// <summary>A ring of light that widens to ai[0] px, hitting everything it sweeps over once.</summary>
	public class HymnRing : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		private float Radius => Projectile.ai[0] * (1f - Projectile.timeLeft / 24f) + 10f;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float d = Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center));
			return d <= Radius;
		}

		public override void AI() => Projectile.Opacity = Projectile.timeLeft / 24f;

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float s = Radius * 2f / tex.Width;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 245, 200, 0) * Projectile.Opacity, 0f, tex.Size() / 2f, s, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Drone: fires lasers. Right-click with the remote to mark the enemy nearest the cursor; drones focus it, and every 3 s fire a joined beam.</summary>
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
			Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
			NPC marked = w.droneMarkTime > 0 && Main.npc[w.droneMark].CanBeChasedBy() ? Main.npc[w.droneMark] : null;
			NPC target = marked ?? FindTarget(owner, 650f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				float side = (Projectile.minionPos % 2 == 0 ? -1 : 1) * (180f + Projectile.minionPos * 10f);
				MoveTowards(target.Center + new Vector2(side, -120f), 10f, 15f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 25 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f, ModContent.ProjectileType<RemoteLaser>(), Projectile.damage, 1f);
				}
				if (marked != null && Projectile.owner == Main.myPlayer && Main.GameUpdateCount % 180 == (ulong)(Projectile.minionPos * 2 % 180)) {
					W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, marked.Center, Projectile.damage * 2, Projectile.owner, W5Style.Electric, DamageClass.Summon, 16);
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 3) % 2;
		}
	}

	public class RemoteLaser : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 4;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 6;
			Projectile.height = 6;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.2f, 0.2f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 120, 120, 100), 0.6f, 0.15f);
			return false;
		}
	}

	// ================================================================== summon: sentries
	/// <summary>Shared floating sentry: stays where it was placed and calls <see cref="Fire"/> at the nearest enemy every <see cref="Rate"/> ticks.</summary>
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

		protected virtual void Idle() { }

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
			Idle();
			Projectile.position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + Projectile.whoAmI) * 0.2f;
		}
	}

	/// <summary>Keeper's Censer lantern: shoots homing flames, and its glow sets nearby enemies alight.</summary>
	public class KeeperLantern : W6AirSentry
	{
		protected override int Rate => 45;

		protected override void Fire(NPC target) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 7f,
				ModContent.ProjectileType<KeeperFlame>(), Projectile.damage, 1f, Projectile.owner);
			p.DamageType = DamageClass.Summon;
		}

		protected override void Idle() {
			Lighting.AddLight(Projectile.Center, 0.3f, 0.8f, 0.7f);
			if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.ai[0] % 30 == 0) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < 180f) {
						npc.AddBuff(BuffID.OnFire, 90);
					}
				}
			}
		}
	}

	public class KeeperFlame : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			if (++Projectile.frameCounter > 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.07f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(120, 255, 220));
			return false;
		}
	}

	/// <summary>Compass sentry: fires four needles of light that swing round to converge on its target.</summary>
	public class CompassSentry : W6AirSentry
	{
		protected override int Rate => 80;

		protected override void Fire(NPC target) {
			float toTarget = (target.Center - Projectile.Center).ToRotation();
			for (int i = 0; i < 4; i++) {
				float start = toTarget + MathHelper.PiOver4 + MathHelper.PiOver2 * i;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CompassNeedle>(),
					Projectile.damage, 1f, Projectile.owner, start, toTarget, Projectile.whoAmI);
				p.DamageType = DamageClass.Summon;
			}
		}
	}

	/// <summary>A needle of light from its sentry (ai[2]) that turns from ai[0] to ai[1] over its life, hitting what it sweeps.</summary>
	public class CompassNeedle : ModProjectile
	{
		public const float Length = 480f;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		private float Angle {
			get {
				float t = MathHelper.SmoothStep(0f, 1f, Math.Min(1f, (30 - Projectile.timeLeft) / 22f));
				return Utils.AngleLerp(Projectile.ai[0], Projectile.ai[1], t);
			}
		}

		public override void AI() {
			Projectile sentry = Main.projectile[(int)Projectile.ai[2]];
			if (sentry.active) {
				Projectile.Center = sentry.Center;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 8f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float _ = 0f;
			Vector2 end = Projectile.Center + Angle.ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 10f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 scale = new(Length / tex.Width, 1f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(190, 225, 255, 0) * Projectile.Opacity, Angle, new Vector2(0, tex.Height / 2f),
				scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Wraithbell: tolls when enemies come close. Each toll adds a knell to enemies in range; the third knell dooms them for a heavy hit.</summary>
	public class WraithbellSentry : W6AirSentry
	{
		protected override int Rate => 60;
		protected override float Range => 260f;

		protected override void Fire(NPC target) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<KnellRing>(),
				Projectile.damage, 3f, Projectile.owner, 240f);
			p.DamageType = DamageClass.Summon;
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f }, Projectile.Center);
		}
	}

	/// <summary>A tolling ring. Every enemy it hits gains a knell; at three knells, the enemy takes a heavy doom hit.</summary>
	public class KnellRing : HymnRing
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (r.knellTime <= 0) {
				r.knells = 0;
			}
			r.knells++;
			r.knellTime = 300;
			if (r.knells >= 3) {
				r.knells = 0;
				Main.player[Projectile.owner].ApplyDamageToNPC(target, Projectile.damage * 4, 0f, 0, false, DamageClass.Summon);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(target.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(6f, 6f), 100, default, 1.4f).noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.Item119, target.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float radius = Projectile.ai[0] * (1f - Projectile.timeLeft / 24f) + 10f;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(170, 255, 235, 0) * Projectile.Opacity, 0f, tex.Size() / 2f, radius * 2f / tex.Width,
				SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Clockwork sentry: fires a brass bolt every 30 ticks; on every fourth beat, all your clock sentries fire a synchronized triple volley.</summary>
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
				bool volley = Main.GameUpdateCount % 120 == 0;
				Vector2 dir = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX);
				for (int i = volley ? -1 : 0; i <= (volley ? 1 : 0); i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, dir.RotatedBy(i * 0.15f) * 12f, ModContent.ProjectileType<ClockBolt>(),
						volley ? (int)(Projectile.damage * 1.3f) : Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
				if (volley) {
					SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.6f, Volume = 0.5f }, Projectile.Center);
				}
			}
			Projectile.rotation = 0f;
		}
	}

	public class ClockBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 4;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.12f);
			return false;
		}
	}

	/// <summary>Pod sentry: stockpiles seed pods while nothing is near (up to six), then fires the whole stock as a salvo at the first enemy.</summary>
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
			if (target == null) {
				if (Projectile.ai[0] >= 40 && Projectile.ai[1] < 6) {
					Projectile.ai[0] = 0;
					Projectile.ai[1]++;
				}
				return;
			}
			if (Projectile.ai[0] < 30 || Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile.ai[0] = 0;
			int shots = 1 + (int)Projectile.ai[1];
			Projectile.ai[1] = 0;
			Projectile.netUpdate = true;
			Vector2 dir = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX);
			for (int i = 0; i < shots; i++) {
				float spread = shots == 1 ? 0f : (i / (float)(shots - 1) - 0.5f) * 0.6f;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, dir.RotatedBy(spread) * Main.rand.NextFloat(9f, 11f),
					ModContent.ProjectileType<PodSeed>(), Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
		}

		public override void PostDraw(Color lightColor) {
			for (int i = 0; i < (int)Projectile.ai[1]; i++) {
				Vector2 at = Projectile.Top + new Vector2((i - 2.5f) * 5f, -4f) - Main.screenPosition;
				Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 3, 3), new Color(255, 160, 200), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
			}
		}
	}

	public class PodSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.08f;
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch);
			}
		}
	}

	/// <summary>Canopic jar: lobs curse orbs. Enemies that die near it fill it with souls; at four souls it releases a homing spirit.</summary>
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
					ModContent.ProjectileType<CanopicCurse>(), Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
			if (Projectile.ai[1] >= 4 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[1] = 0;
				Projectile.netUpdate = true;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, new Vector2(0, -4f), ModContent.ProjectileType<CanopicSpirit>(),
					Projectile.damage * 4, 3f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
				SoundEngine.PlaySound(SoundID.Zombie53, Projectile.Center);
			}
			if (Projectile.ai[1] > 0 && Main.rand.NextBool(12 - (int)Projectile.ai[1] * 2)) {
				Dust.NewDustDirect(Projectile.Top - new Vector2(6, 4), 12, 4, DustID.Ghost, 0, -1f, 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Called (owner client) when an enemy dies within 300 px of any canopic jar; see <see cref="ReworkNPC"/>.</summary>
		public void AddSoul() {
			Projectile.ai[1] = Math.Min(4, Projectile.ai[1] + 1);
			Projectile.netUpdate = true;
		}
	}

	/// <summary>A curse orb: lobbed up, then it seeks the nearest enemy.</summary>
	public class CanopicCurse : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.rotation += 0.15f;
			if (++Projectile.localAI[0] > 15) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.07f);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Cursed, 60);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(240, 220, 120));
			return false;
		}
	}

	public class CanopicSpirit : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 900f);
			if (t != null && Projectile.timeLeft < 280) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f, 0.06f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.6f, 0.6f);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage / 2, 4f, Projectile.owner, W5Style.Sand, DamageClass.Summon);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 240, 230, 120), 0.5f, 0.08f);
			return false;
		}
	}

	// ================================================================== summon: whip
	/// <summary>Shade Whip: each hit adds a shade to the enemy; the third hit within 2 s tears them loose in a shade burst.</summary>
	public class ShadeWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ShadeTag>();
		protected override Color LineColor => new Color(120, 110, 200);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 26;
			Projectile.WhipSettings.RangeMultiplier = 1.5f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			base.OnHitNPC(target, hit, damageDone);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (r.shadeTime <= 0) {
				r.shades = 0;
			}
			r.shades++;
			r.shadeTime = 120;
			if (r.shades >= 3) {
				r.shades = 0;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ShadeBurst>(),
					(int)(damageDone * 1.5f), 4f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
		}
	}

	public class ShadeBurst : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 140;
			Projectile.height = 140;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Projectile.timeLeft > 18 ? null : false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item103, Projectile.Center);
			}
			Projectile.rotation -= 0.12f;
			Projectile.Opacity = Projectile.timeLeft / 24f;
			Projectile.scale = 0.6f + (24 - Projectile.timeLeft) / 24f * 0.6f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(160, 140, 255));
			return false;
		}
	}
}
