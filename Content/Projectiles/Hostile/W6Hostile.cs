using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Projectiles.Hostile
{
	/// <summary>Shared colours for wave 6 hostile projectiles, picked by index.</summary>
	public static class HColor
	{
		public const int Earth = 0, Wisp = 1, Leaf = 2, Steel = 3, Brass = 4, Petal = 5, Sand = 6, Eclipse = 7, Star = 8, Holy = 9, Blood = 10, Ink = 11, Ice = 12;

		private static readonly Color[] colors = {
			new Color(190, 140, 90), new Color(120, 255, 220), new Color(130, 230, 90), new Color(220, 225, 240), new Color(255, 190, 80),
			new Color(255, 140, 200), new Color(255, 215, 120), new Color(170, 90, 255), new Color(140, 220, 255), new Color(255, 245, 200),
			new Color(255, 70, 70), new Color(130, 90, 200), new Color(170, 230, 255),
		};

		public static Color Of(float index) => colors[Math.Clamp((int)index, 0, colors.Length - 1)];

		/// <summary>Draws a glowing, tinted copy of a projectile's texture with a white core.</summary>
		public static void DrawGlow(Projectile p, Color c, float coreScale = 0.6f) {
			Texture2D tex = TextureAssets.Projectile[p.type].Value;
			Vector2 pos = p.Center - Main.screenPosition;
			Color glow = c;
			glow.A = 0;
			for (int k = p.oldPos.Length - 1; k >= 0; k--) {
				if (p.oldPos[k] == Vector2.Zero) {
					continue;
				}
				float t = 1f - k / (float)p.oldPos.Length;
				Main.EntitySpriteDraw(tex, p.oldPos[k] + p.Size / 2f - Main.screenPosition, null, glow * 0.35f * t * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * t, SpriteEffects.None, 0);
			}
			Main.EntitySpriteDraw(tex, pos, null, glow * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * 1.3f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, new Color(255, 255, 255, 0) * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * coreScale, SpriteEffects.None, 0);
		}
	}

	/// <summary>
	/// General hostile bolt. ai[0] = colour, ai[1] = behaviour (0 straight, 1 gentle homing, 2 accelerating, 3 falling under gravity, 4 decelerate then dash at the nearest player).
	/// </summary>
	public class HOrb : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			switch ((int)Projectile.ai[1]) {
				case 1: {
					Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
					if (Projectile.localAI[0] < 120 && target.active && !target.dead) {
						float speed = Projectile.velocity.Length();
						Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed, 0.025f);
					}
					break;
				}
				case 2:
					if (Projectile.velocity.Length() < 18f) {
						Projectile.velocity *= 1.03f;
					}
					break;
				case 3:
					Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 12f);
					break;
				case 4:
					if (Projectile.localAI[0] < 40) {
						Projectile.velocity *= 0.93f;
					}
					else if (Projectile.localAI[0] == 40) {
						Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
						Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 13f;
					}
					break;
			}
			Projectile.rotation += 0.15f;
			Lighting.AddLight(Projectile.Center, HColor.Of(Projectile.ai[0]).ToVector3() * 0.4f);
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, HColor.Of(Projectile.ai[0]));
			return false;
		}
	}

	/// <summary>A pointed shard that faces its direction of travel. Same ai[] as <see cref="HOrb"/>.</summary>
	public class HShard : HOrb
	{
		public override void AI() {
			base.AI();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	/// <summary>
	/// Telegraphed beam. Starts at its spawn point. ai[0] = angle, ai[1] = colour, ai[2] = NPC to follow + 1 (0 = fixed).
	/// velocity.X = turn speed per tick, velocity.Y = length (default 1400).
	/// Warns for <see cref="Warning"/> ticks, then deals damage for <see cref="Active"/> ticks.
	/// </summary>
	public class HBeam : ModProjectile
	{
		public const int Warning = 45;
		public const int Active = 24;

		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		private float Length => Projectile.velocity.Y > 0 ? Projectile.velocity.Y : 1400f;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			int follow = (int)Projectile.ai[2] - 1;
			if (follow >= 0 && follow < Main.maxNPCs && Main.npc[follow].active) {
				Projectile.Center = Main.npc[follow].Center;
			}
			Projectile.ai[0] += Projectile.velocity.X;
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] == Warning) {
				SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.5f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[0] >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float _ = 0f;
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 18f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Length;
			Color c = HColor.Of(Projectile.ai[1]);
			c.A = 0;
			if (Projectile.localAI[0] < Warning) {
				float t = Projectile.localAI[0] / Warning;
				W5.DrawLine(Projectile.Center, end, c * (0.25f + 0.35f * t), 2f + 2f * t);
			}
			else {
				float t = Math.Min(1f, Projectile.timeLeft / 8f);
				W5.DrawLine(Projectile.Center, end, c * 0.8f * t, 26f * t);
				W5.DrawLine(Projectile.Center, end, new Color(255, 255, 255, 0) * t, 9f * t);
			}
			return false;
		}
	}

	/// <summary>Marked circle that detonates. ai[0] = colour, ai[1] = radius, ai[2] = delay in ticks.</summary>
	public class HZone : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		private int Delay => Math.Max(10, (int)Projectile.ai[2]);

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] == Delay) {
				SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
				for (int i = 0; i < 24; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(Projectile.ai[1] / 14f, Projectile.ai[1] / 14f),
						100, HColor.Of(Projectile.ai[0]), 1.3f).noGravity = true;
				}
			}
			if (Projectile.localAI[0] > Delay + 8) {
				Projectile.Kill();
			}
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[0] >= Delay && Projectile.localAI[0] <= Delay + 4;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Projectile.ai[1], targetHitbox);

		public override bool PreDraw(ref Color lightColor) {
			Color c = HColor.Of(Projectile.ai[0]);
			c.A = 0;
			float r = Projectile.ai[1];
			float t = Math.Min(1f, Projectile.localAI[0] / Delay);
			int segments = 40;
			for (int i = 0; i < segments; i++) {
				Vector2 a = Projectile.Center + (MathHelper.TwoPi * i / segments).ToRotationVector2() * r;
				Vector2 b = Projectile.Center + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * r;
				W5.DrawLine(a, b, c * (0.4f + 0.5f * t), 2f);
			}
			if (Projectile.localAI[0] < Delay) {
				Texture2D tex = TextureAssets.Projectile[Type].Value;
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c * 0.18f, 0f, tex.Size() / 2f, r * 2f * t / tex.Width, SpriteEffects.None, 0);
			}
			else {
				Texture2D tex = TextureAssets.Projectile[Type].Value;
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c * 0.7f, 0f, tex.Size() / 2f, r * 2f / tex.Width, SpriteEffects.None, 0);
			}
			return false;
		}
	}

	/// <summary>Expanding ring. Hurts players near its edge. ai[0] = colour, ai[1] = growth per tick, ai[2] = max radius.</summary>
	public class HRing : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
		}

		public override bool ShouldUpdatePosition() => false;

		private float Radius => Projectile.localAI[0] * Math.Max(1f, Projectile.ai[1]);

		public override void AI() {
			Projectile.localAI[0]++;
			if (Radius > Math.Max(200f, Projectile.ai[2])) {
				Projectile.Kill();
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float d = Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center);
			return Math.Abs(d - Radius) < 14f + targetHitbox.Width / 2f;
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = HColor.Of(Projectile.ai[0]);
			c.A = 0;
			float fade = Math.Min(1f, (Math.Max(200f, Projectile.ai[2]) - Radius) / 60f);
			int segments = 60;
			for (int i = 0; i < segments; i++) {
				Vector2 a = Projectile.Center + (MathHelper.TwoPi * i / segments).ToRotationVector2() * Radius;
				Vector2 b = Projectile.Center + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * Radius;
				W5.DrawLine(a, b, c * 0.8f * fade, 8f);
				W5.DrawLine(a, b, new Color(255, 255, 255, 0) * 0.6f * fade, 3f);
			}
			return false;
		}
	}

	/// <summary>Column warning, then a hazard that falls from above. ai[0] = colour, ai[1] = warning ticks.</summary>
	public class HFalling : HShard
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HShard";

		private int Warn => Math.Max(10, (int)Projectile.ai[1]);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.timeLeft = 400;
		}

		public override void AI() {
			Projectile.localAI[1]++;
			if (Projectile.localAI[1] < Warn) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.localAI[1] / Warn;
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
					Dust.NewDustPerfect(Projectile.Center + new Vector2(0, Main.rand.NextFloat(0, 600)), DustID.RainbowMk2, Vector2.Zero, 150,
						HColor.Of(Projectile.ai[0]), 0.7f).noGravity = true;
				}
			}
			else if (Projectile.localAI[1] == Warn) {
				Projectile.velocity = new Vector2(0, 16f);
			}
			Projectile.rotation = MathHelper.Pi;
			Lighting.AddLight(Projectile.Center, HColor.Of(Projectile.ai[0]).ToVector3() * 0.4f);
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[1] >= Warn;
	}

	/// <summary>Shockwave that runs along the ground. ai[0] = colour. Moves horizontally at velocity.X and hugs the floor.</summary>
	public class HWave : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = 0f;
			if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Bottom.Y - 8f, out float ground)) {
				Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
			}
			if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Dirt, 0, -3f).noGravity = false;
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 15f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Color c = HColor.Of(Projectile.ai[0]);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, c, 0.6f) * Projectile.Opacity, 0f, tex.Size() / 2f, 1f,
				Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}
}
