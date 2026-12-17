using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Visual and debuff flavour shared by the wave 5 bursts and beams.</summary>
	public enum W5Style
	{
		Fire, Ice, Ink, Star, Light, Void, Water, Electric, Music, Steel, Spore, Lunar, Bone, Sand, Petal, Brass, Leaf
	}

	public static class W5
	{
		public static NPC ClosestExcept(Vector2 from, float range, int exceptWhoAmI) {
			NPC best = null;
			float bestDist = range;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.whoAmI == exceptWhoAmI || !npc.CanBeChasedBy()) {
					continue;
				}
				float d = Vector2.Distance(from, npc.Center);
				if (d < bestDist) {
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}

		/// <summary>Spawns a circular burst that hits every enemy inside it once. Call only on the owner's client.</summary>
		public static Projectile Burst(IEntitySource source, Vector2 center, float radius, int damage, float knockback, int owner, W5Style style,
			DamageClass damageClass, int excludeNPC = -1) {
			Projectile p = Projectile.NewProjectileDirect(source, center, Vector2.Zero, ModContent.ProjectileType<W5Burst>(), Math.Max(1, damage), knockback,
				owner, radius, (int)style, excludeNPC + 1);
			p.DamageType = damageClass;
			return p;
		}

		/// <summary>Spawns a beam from start to end that hits every enemy on the line once.</summary>
		public static Projectile Beam(IEntitySource source, Vector2 start, Vector2 end, int damage, int owner, W5Style style, DamageClass damageClass, int life = 12) {
			Projectile p = Projectile.NewProjectileDirect(source, start, end - start, ModContent.ProjectileType<W5Beam>(), Math.Max(1, damage), 0f,
				owner, (int)style, life);
			p.DamageType = damageClass;
			return p;
		}

		public static Color ColorOf(W5Style style) => style switch {
			W5Style.Fire => new Color(255, 140, 50),
			W5Style.Ice => new Color(150, 220, 255),
			W5Style.Ink => new Color(90, 60, 140),
			W5Style.Star => new Color(255, 230, 140),
			W5Style.Light => new Color(255, 250, 220),
			W5Style.Void => new Color(120, 60, 200),
			W5Style.Water => new Color(80, 180, 230),
			W5Style.Electric => new Color(140, 230, 255),
			W5Style.Music => new Color(255, 150, 220),
			W5Style.Steel => new Color(210, 215, 230),
			W5Style.Spore => new Color(90, 156, 255),
			W5Style.Lunar => new Color(120, 255, 210),
			W5Style.Bone => new Color(230, 225, 200),
			W5Style.Petal => new Color(255, 140, 200),
			W5Style.Brass => new Color(255, 190, 80),
			W5Style.Leaf => new Color(130, 230, 90),
			_ => new Color(230, 200, 130),
		};

		public static int DustOf(W5Style style) => style switch {
			W5Style.Fire => DustID.Torch,
			W5Style.Ice => DustID.IceTorch,
			W5Style.Ink => DustID.Shadowflame,
			W5Style.Star => DustID.YellowStarDust,
			W5Style.Light => DustID.GoldFlame,
			W5Style.Void => DustID.PurpleTorch,
			W5Style.Water => DustID.DungeonWater,
			W5Style.Electric => DustID.Electric,
			W5Style.Music => DustID.PinkTorch,
			W5Style.Steel => DustID.Silver,
			W5Style.Spore => DustID.GlowingMushroom,
			W5Style.Lunar => DustID.Vortex,
			W5Style.Bone => DustID.Bone,
			W5Style.Petal => DustID.PinkFairy,
			W5Style.Brass => DustID.Copper,
			W5Style.Leaf => DustID.JungleGrass,
			_ => DustID.Sand,
		};

		/// <summary>Applies the debuff that goes with a style, if any.</summary>
		public static void ApplyStyleDebuff(NPC target, W5Style style) {
			switch (style) {
				case W5Style.Fire:
					target.AddBuff(BuffID.OnFire, 180);
					break;
				case W5Style.Ice:
					target.AddBuff(ModContent.BuffType<Chilled>(), 120);
					break;
				case W5Style.Ink:
					target.AddBuff(ModContent.BuffType<Inked>(), 120);
					break;
				case W5Style.Lunar:
					target.AddBuff(BuffID.Daybreak, 120);
					break;
			}
		}

		public static void DrawLine(Vector2 start, Vector2 end, Color color, float width) {
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Vector2 diff = end - start;
			Main.EntitySpriteDraw(pixel, start - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, diff.ToRotation(), new Vector2(0f, 0.5f),
				new Vector2(diff.Length(), width), SpriteEffects.None, 0);
		}

		public static bool CircleHitsRect(Vector2 center, float radius, Rectangle rect) {
			float cx = MathHelper.Clamp(center.X, rect.Left, rect.Right);
			float cy = MathHelper.Clamp(center.Y, rect.Top, rect.Bottom);
			return Vector2.DistanceSquared(center, new Vector2(cx, cy)) <= radius * radius;
		}
	}

	/// <summary>
	/// Invisible circular burst. ai[0] = radius, ai[1] = <see cref="W5Style"/>, ai[2] = excluded NPC + 1.
	/// Hits each enemy inside once. The spawner sets DamageType.
	/// </summary>
	public class W5Burst : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		private W5Style Style => (W5Style)(int)Projectile.ai[1];

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 4;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				float r = Projectile.ai[0];
				int dust = W5.DustOf(Style);
				int count = (int)MathHelper.Clamp(r / 4f, 8, 48);
				for (int i = 0; i < count; i++) {
					Vector2 dir = (MathHelper.TwoPi * i / count).ToRotationVector2();
					Dust d = Dust.NewDustPerfect(Projectile.Center + dir * r * 0.3f, dust, dir * r / 14f, 100, default, 1.4f);
					d.noGravity = true;
				}
				SoundStyle sound = Style switch {
					W5Style.Ice => SoundID.Item27,
					W5Style.Music => SoundID.Item26,
					W5Style.Electric => SoundID.Item94,
					W5Style.Water => SoundID.Item86,
					W5Style.Steel => SoundID.Item37,
					W5Style.Bone => SoundID.NPCHit2,
					_ => SoundID.Item14,
				};
				SoundEngine.PlaySound(sound with { Volume = 0.5f }, Projectile.Center);
			}
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.6f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Projectile.ai[0], targetHitbox);

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[2] - 1 ? false : null;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>A beam from Center to Center + velocity. ai[0] = <see cref="W5Style"/>, ai[1] = lifetime. Hits each enemy on the line once.</summary>
	public class W5Beam : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		private W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				if (Projectile.ai[1] > 0) {
					Projectile.timeLeft = (int)Projectile.ai[1];
				}
				Vector2 end = Projectile.Center + Projectile.velocity;
				int dust = W5.DustOf(Style);
				int steps = (int)(Projectile.velocity.Length() / 12f);
				for (int i = 0; i <= steps; i++) {
					Dust d = Dust.NewDustPerfect(Vector2.Lerp(Projectile.Center, end, i / (float)Math.Max(1, steps)), dust, Main.rand.NextVector2Circular(1f, 1f), 100, default, 1.1f);
					d.noGravity = true;
				}
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.localAI[1]++ > 3) {
				return false; // only the first few ticks deal damage; the rest is the fading line
			}
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Projectile.velocity, 14f, ref _);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) {
			float life = Projectile.ai[1] > 0 ? Projectile.ai[1] : 12f;
			float t = Projectile.timeLeft / life;
			Color c = W5.ColorOf(Style);
			c.A = 0;
			W5.DrawLine(Projectile.Center, Projectile.Center + Projectile.velocity, c * t, 10f * t + 2f);
			W5.DrawLine(Projectile.Center, Projectile.Center + Projectile.velocity, new Color(255, 255, 255, 0) * t, 3f * t + 1f);
			return false;
		}
	}

	/// <summary>Shared spear thrust, the same motion as the Prism Lance. ai[2] = 1 makes it a mirrored, see-through copy.</summary>
	public abstract class W5Spear : ModProjectile
	{
		protected virtual float MinReach => 28f;
		protected virtual float MaxReach => 110f;
		protected bool Mirrored => Projectile.ai[2] == 1f;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			if (!Mirrored) {
				player.heldProj = Projectile.whoAmI;
			}
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * MinReach, Projectile.velocity * MaxReach, progress);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			ExtraAI(player);
			return false;
		}

		protected virtual void ExtraAI(Player player) { }

		public override Color? GetAlpha(Color lightColor) => Mirrored ? new Color(200, 220, 255, 100) * 0.7f : null;
	}
}
