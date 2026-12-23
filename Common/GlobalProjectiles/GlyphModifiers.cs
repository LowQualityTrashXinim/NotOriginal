using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalProjectiles
{
	// Glyph behaviours, written as ProjectileAIModify from the stat system. They are shared instances, so any
	// per-shot state lives on InscribedShot (G(p)). Helix and Ping-Pong use the stat system's own modifiers.

	static class GlyphFx
	{
		public static InscribedShot G(Projectile p) => p.GetGlobalProjectile<InscribedShot>();

		public static Projectile Child(Projectile p, Vector2 at, Vector2 velocity, float damageMult) {
			Projectile c = Projectile.NewProjectileDirect(p.GetSource_FromThis("Glyph"), at, velocity, p.type, Math.Max(1, (int)(p.damage * damageMult)), p.knockBack * 0.6f, p.owner, p.ai[0], p.ai[1], p.ai[2]);
			c.GetGlobalProjectile<InscribedShot>().child = true;
			return c;
		}

		public static NPC Nearest(Vector2 at, float range, int except = -1) {
			NPC best = null;
			float d = range * range;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.whoAmI == except || !n.CanBeChasedBy()) continue;
				float dd = Vector2.DistanceSquared(n.Center, at);
				if (dd < d) {
					d = dd;
					best = n;
				}
			}
			return best;
		}

		public static void Spark(Vector2 at, int dust, int count, float speed) {
			for (int i = 0; i < count; i++) {
				Dust d = Dust.NewDustPerfect(at, dust, Main.rand.NextVector2Circular(speed, speed), 100, default, 1.1f);
				d.noGravity = true;
			}
		}
	}

	/// <summary>Return Glyph: after a short flight, shots turn back and fly through enemies to you.</summary>
	public class GlyphMod_Return : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.timer < 22) return;
			if (!g.returning) {
				g.returning = true;
				p.tileCollide = false;
				if (p.penetrate > 0) p.penetrate++;
			}
			Player owner = Main.player[p.owner];
			Vector2 to = owner.Center - p.Center;
			float speed = Math.Max(g.speed, 8f) * 1.15f;
			p.velocity = Vector2.Lerp(p.velocity, to.SafeNormalize(Vector2.Zero) * speed, 0.14f);
			if (to.LengthSquared() < 28f * 28f) p.Kill();
		}
	}

	/// <summary>Apex Glyph: at the top of its flight a shot splits into two more at half damage.</summary>
	public class GlyphMod_Apex : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.child || g.done || g.timer != 18 || p.owner != Main.myPlayer) return;
			g.done = true;
			for (int k = -1; k <= 1; k += 2) {
				GlyphFx.Child(p, p.Center, p.velocity.RotatedBy(MathHelper.ToRadians(16 * k)), 0.5f);
			}
			GlyphFx.Spark(p.Center, DustID.GoldFlame, 8, 2.5f);
		}
	}

	/// <summary>Gravity Glyph: where a shot ends, nearby enemies are pulled in.</summary>
	public class GlyphMod_Gravity : ProjectileAIModify
	{
		public override void OnKill(Projectile p) {
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy() || n.boss || n.knockBackResist <= 0f) continue;
				Vector2 to = p.Center - n.Center;
				float dist = to.Length();
				if (dist > 128f || dist < 8f) continue;
				n.velocity += to / dist * 7f * n.knockBackResist;
				n.netUpdate = true;
			}
			for (int i = 0; i < 14; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(70f, 70f);
				Dust d = Dust.NewDustPerfect(p.Center + off, DustID.PurpleTorch, -off * 0.08f, 100, default, 1.2f);
				d.noGravity = true;
			}
		}
	}

	/// <summary>Spiral Glyph: shots curl outward in a widening spiral.</summary>
	public class GlyphMod_Spiral : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			p.velocity = p.velocity.RotatedBy(0.22f / (1f + g.timer * 0.06f));
		}
	}

	/// <summary>Mine Glyph: shots leave small mines behind them as they fly.</summary>
	public class GlyphMod_Mine : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.child || g.timer % 20 != 10 || p.owner != Main.myPlayer) return;
			Projectile m = Projectile.NewProjectileDirect(p.GetSource_FromThis("Glyph"), p.Center, Vector2.Zero, ModContent.ProjectileType<GlyphMine>(), Math.Max(1, p.damage / 3), 1f, p.owner);
			m.DamageType = p.DamageType;
		}
	}

	/// <summary>Seeking Glyph: shots gently home on the nearest enemy.</summary>
	public class GlyphMod_Seek : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.timer < 6) return;
			NPC t = GlyphFx.Nearest(p.Center, 420f);
			if (t == null) return;
			float speed = Math.Max(p.velocity.Length(), 4f);
			p.velocity = Vector2.Lerp(p.velocity, (t.Center - p.Center).SafeNormalize(Vector2.Zero) * speed, 0.08f);
		}
	}

	/// <summary>Zigzag Glyph: shots snap left and right as they fly.</summary>
	public class GlyphMod_Zigzag : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.timer == 1) {
				p.velocity = p.velocity.RotatedBy(MathHelper.ToRadians(-30));
			}
			else if (g.timer % 10 == 0) {
				p.velocity = p.velocity.RotatedBy(MathHelper.ToRadians(g.timer / 10 % 2 == 0 ? -60 : 60));
			}
		}
	}

	/// <summary>Surge Glyph: shots keep speeding up, to two and a half times their speed.</summary>
	public class GlyphMod_Surge : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (p.velocity.Length() < g.speed * 2.5f) p.velocity *= 1.035f;
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustPerfect(p.Center, DustID.Electric, -p.velocity * 0.1f, 100, default, 0.6f);
				d.noGravity = true;
			}
		}
	}

	/// <summary>Tide Glyph: shots ride a wave.</summary>
	public class GlyphMod_Tide : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			p.velocity = p.velocity.RotatedBy(Math.Cos(g.timer * 0.3f) * 0.12f);
		}
	}

	/// <summary>Echo Glyph: when a shot ends, a ghost copy flies the same path again.</summary>
	public class GlyphMod_Echo : ProjectileAIModify
	{
		public override void OnKill(Projectile p) {
			InscribedShot g = GlyphFx.G(p);
			if (g.child || p.owner != Main.myPlayer || p.damage <= 0) return;
			Projectile c = GlyphFx.Child(p, g.origin, g.direction * Math.Max(g.speed, 4f), 0.4f);
			c.alpha = Math.Max(c.alpha, 120);
			GlyphFx.Spark(g.origin, DustID.SpectreStaff, 8, 2f);
		}
	}

	/// <summary>Shard Glyph: hits throw two homing shards at other enemies.</summary>
	public class GlyphMod_Shard : ProjectileAIModify
	{
		public override void OnHitNPC(Projectile p, NPC target) {
			InscribedShot g = GlyphFx.G(p);
			if (g.child || g.cooldown > 0 || p.owner != Main.myPlayer) return;
			g.cooldown = 15;
			for (int i = 0; i < 2; i++) {
				NPC other = GlyphFx.Nearest(target.Center, 360f, target.whoAmI);
				Vector2 dir = other != null ? (other.Center - target.Center).SafeNormalize(Vector2.UnitY) : Main.rand.NextVector2Unit();
				Projectile b = Projectile.NewProjectileDirect(p.GetSource_FromThis("Glyph"), target.Center, dir.RotatedByRandom(0.5f) * 10f,
					ModContent.ProjectileType<CardBolt>(), Math.Max(1, p.damage / 5), 1f, p.owner, (int)W5Style.Star, 1, 0f);
				b.DamageType = p.DamageType;
				b.GetGlobalProjectile<InscribedShot>().child = true;
			}
		}
	}

	/// <summary>Ricochet Glyph has no AI of its own: the bounce is in <see cref="InscribedShot.OnTileCollide"/>. This adds a spark trail.</summary>
	public class GlyphMod_Ricochet : ProjectileAIModify
	{
		public override void PostAI(Projectile p) {
			if (Main.rand.NextBool(4)) {
				Dust d = Dust.NewDustPerfect(p.Center, DustID.Torch, -p.velocity * 0.05f, 100, default, 0.7f);
				d.noGravity = true;
			}
		}
	}
}
