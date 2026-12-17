using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Glowcap Staff minion: a floating mushroom that shoots spores.</summary>
	public class GlowcapMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<GlowcapBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 56f, 32f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			if (target != null) {
				MoveTowards(target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -150 : 150, -110), 7f, 20f);
				Projectile.ai[0]++;
				if (Projectile.ai[0] >= 38) {
					Projectile.ai[0] = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 9f;
						Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<FriendlySpore>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
						p.DamageType = DamageClass.Summon;
					}
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.4f, Pitch = -0.3f }, Projectile.Center);
				}
			}
			else {
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 12f : 5f, dist > 600 ? 40f : 25f);
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			if (++Projectile.frameCounter >= 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
			Lighting.AddLight(Projectile.Center, 0.05f, 0.2f, 0.45f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f);
	}

	/// <summary>Conductor's Baton minion: a singing echo that fires piercing sound notes.</summary>
	public class ChoristerMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ChoristerBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 30;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 70f, 34f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 1000f);
			if (target != null) {
				float angle = Main.GameUpdateCount * 0.03f + Projectile.minionPos * 1.3f;
				MoveTowards(target.Center + angle.ToRotationVector2() * 220f, 16f, 15f);
				Projectile.ai[0]++;
				if (Projectile.ai[0] >= 24) {
					Projectile.ai[0] = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<SonicNote>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
					}
					SoundEngine.PlaySound(SoundID.Item26 with { Volume = 0.3f, Pitch = Main.rand.NextFloat(-0.2f, 0.6f) }, Projectile.Center);
				}
			}
			else {
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 18f : 8f, 18f);
			}
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
			Lighting.AddLight(Projectile.Center, 0.4f, 0.35f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * 0.9f;
	}

	/// <summary>Sound note that weaves along a sine wave and pierces.</summary>
	public class SonicNote : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.ai[0]++;
			// Weave by rotating the velocity back and forth.
			Projectile.velocity = Projectile.velocity.RotatedBy(System.Math.Cos(Projectile.ai[0] * 0.3f) * 0.08f);
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.2f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.25f, 0.5f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Expanding shockwave ring that hits every enemy it reaches once. Reverb Hammer.</summary>
	public class ReverbShockwave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";
		private const float MaxRadius = 170f;
		private float Radius => MaxRadius * (1f - Projectile.timeLeft / 18f);

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 c = Projectile.Center;
			Vector2 closest = new Vector2(MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom));
			return Vector2.Distance(c, closest) <= Radius;
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			float scale = Radius * 2f / tex.Width;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 220, 160, 0) * (Projectile.timeLeft / 18f), 0f, tex.Size() / 2f, scale, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Encore's homing echo arrow.</summary>
	public class EchoArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 800f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.1f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.35f, 0.25f, 0.55f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(210, 180, 255, 80), 0.5f, 0.08f);
			return false;
		}
	}

	/// <summary>
	/// Last Word: a glyph at the cursor that charges, detonates, then detonates again at half power (the echo).
	/// </summary>
	public class LastWordGlyph : ModProjectile
	{
		private const int Charge = 30;
		private const int EchoAt = 52;
		private const float Radius = 170f;
		private ref float Timer => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = EchoAt + 16;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => (Timer >= Charge && Timer < Charge + 4) || (Timer >= EchoAt && Timer < EchoAt + 4);

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 c = Projectile.Center;
			Vector2 closest = new Vector2(MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom));
			return Vector2.Distance(c, closest) <= Radius;
		}

		public override void AI() {
			Timer++;
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.05f + Timer * 0.004f;
			if (Timer == Charge || Timer == EchoAt) {
				bool echo = Timer == EchoAt;
				if (echo) {
					Projectile.ResetLocalNPCHitImmunity();
					Projectile.damage /= 2;
				}
				SoundEngine.PlaySound((echo ? SoundID.Item62 : SoundID.Item14) with { Pitch = echo ? 0.4f : -0.3f }, Projectile.Center);
				if (Main.netMode != NetmodeID.Server) {
					for (int i = 0; i < 50; i++) {
						Dust d = Dust.NewDustPerfect(Projectile.Center, echo ? DustID.PurpleTorch : DustID.GemDiamond, Main.rand.NextVector2Circular(12f, 12f), 0, default, 1.6f);
						d.noGravity = true;
					}
					Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, echo ? 4f : 8f, 6f, 12, 1200f));
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.55f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			float scale;
			float alpha;
			if (Timer < Charge) {
				scale = 0.4f + Timer / Charge * 0.6f;
				alpha = Timer / Charge;
			}
			else {
				scale = 1f + (Timer - Charge) * 0.04f;
				alpha = 1f - (Timer - Charge) / (Projectile.timeLeft + Timer - Charge);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(230, 220, 255, 0) * alpha, Projectile.rotation, tex.Size() / 2f, scale, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}
	}
}
