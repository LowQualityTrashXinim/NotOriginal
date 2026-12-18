using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Hostile;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.NPCs
{
	/// <summary>
	/// Attack helpers any boss can use (the original bosses aren't all <see cref="BossBase"/>s).
	/// Every spawn happens on the server only. Damage arguments are Normal-mode damage; they are halved
	/// because the game doubles hostile projectile damage.
	/// </summary>
	public static class BossKit
	{
		public static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

		public static int Shoot(NPC npc, Vector2 position, Vector2 velocity, int type, int normalDamage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) {
			if (!Server) {
				return Main.maxProjectiles;
			}
			return Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, type, normalDamage / 2, 0f, Main.myPlayer, ai0, ai1, ai2);
		}

		/// <summary>A harmless warning line from <paramref name="from"/> at <paramref name="angle"/>, shown for <paramref name="life"/> ticks.</summary>
		public static void Telegraph(NPC npc, Vector2 from, float angle, int life, int color, float length = 1400f, bool follow = false) {
			Shoot(npc, from, new Vector2(life, length), ModContent.ProjectileType<HTelegraph>(), 0, angle, color, follow ? npc.whoAmI + 1 : 0);
		}

		/// <summary>A telegraphed beam that passes through <paramref name="point"/> (it warns for <see cref="HBeam.Warning"/> ticks, then strikes).</summary>
		public static void LineThrough(NPC npc, Vector2 point, float angle, int normalDamage, int color, float halfLength = 1000f) {
			Vector2 start = point - angle.ToRotationVector2() * halfLength;
			Shoot(npc, start, new Vector2(0f, halfLength * 2f), ModContent.ProjectileType<HBeam>(), normalDamage, angle, color);
		}

		/// <summary>A telegraphed beam from <paramref name="from"/>, optionally turning (<paramref name="turn"/> rad/tick) and following the boss.</summary>
		public static void Beam(NPC npc, Vector2 from, float angle, int normalDamage, int color, float turn = 0f, bool follow = false, float length = 0f) {
			Shoot(npc, from, new Vector2(turn, length), ModContent.ProjectileType<HBeam>(), normalDamage, angle, color, follow ? npc.whoAmI + 1 : 0);
		}

		public static void Zone(NPC npc, Vector2 at, float radius, int delay, int normalDamage, int color) {
			Shoot(npc, at, Vector2.Zero, ModContent.ProjectileType<HZone>(), normalDamage, color, radius, delay);
		}

		public static void Ring(NPC npc, Vector2 at, float growth, float maxRadius, int normalDamage, int color) {
			Shoot(npc, at, Vector2.Zero, ModContent.ProjectileType<HRing>(), normalDamage, color, growth, maxRadius);
		}

		public static void GroundWave(NPC npc, Vector2 at, float speed, int normalDamage, int color) {
			Shoot(npc, at, new Vector2(speed, 0f), ModContent.ProjectileType<HWave>(), normalDamage, color);
		}

		public static void Falling(NPC npc, Vector2 at, int warning, int normalDamage, int color) {
			Shoot(npc, at, Vector2.Zero, ModContent.ProjectileType<HFalling>(), normalDamage, color, warning);
		}

		/// <summary>Picks a random attack from <paramref name="pool"/> that isn't <paramref name="current"/> (so no attack repeats back to back).</summary>
		public static int Pick(int current, params int[] pool) {
			if (pool.Length == 1) {
				return pool[0];
			}
			int next;
			do {
				next = pool[Main.rand.Next(pool.Length)];
			} while (next == current);
			return next;
		}

		/// <summary>The top of the first solid tile at or below <paramref name="startY"/> (searches 10 tiles up, 35 down).</summary>
		public static bool Ground(float worldX, float startY, out float groundY) {
			return Common.Utilities.WorldHelper.TryFindGround(worldX, startY, out groundY);
		}
	}
}

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>
	/// A harmless warning line. ai[0] = angle, ai[1] = colour, ai[2] = NPC to follow + 1.
	/// velocity = (lifetime in ticks, length). It brightens as it runs out.
	/// </summary>
	public class HTelegraph : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetDefaults() {
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			int follow = (int)Projectile.ai[2] - 1;
			if (follow >= 0 && follow < Main.maxNPCs && Main.npc[follow].active) {
				Projectile.Center = Main.npc[follow].Center;
			}
			if (++Projectile.localAI[0] >= Math.Max(1f, Projectile.velocity.X)) {
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) {
			float t = Projectile.localAI[0] / Math.Max(1f, Projectile.velocity.X);
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Projectile.velocity.Y;
			Color c = HColor.Of(Projectile.ai[1]);
			c.A = 0;
			float flicker = t > 0.75f && (int)(Projectile.localAI[0] / 3) % 2 == 0 ? 1.4f : 1f;
			W5.DrawLine(Projectile.Center, end, c * (0.2f + 0.45f * t) * flicker, 2f + 3f * t);
			return false;
		}
	}
}
