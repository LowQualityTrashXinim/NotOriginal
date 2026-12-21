using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// Spell card turret. ai[0] = style, ai[1] = kind (0 shoots bolts, 1 lightning rod: strikes from the sky,
	/// 2 prism pylon: beam to the nearest enemy, 3 drone: follows its owner and shoots), ai[2] = ticks between attacks.
	/// Range 25 tiles. Its attacks deal the projectile's damage.
	/// </summary>
	public class CardTurret : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];
		int Kind => (int)Projectile.ai[1];

		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Kind == 3) {
				Vector2 home = owner.Center + new Vector2(owner.direction * -30f, -60f + (float)System.Math.Sin(Main.GameUpdateCount * 0.05f) * 6f);
				Projectile.velocity = (home - Projectile.Center) * 0.12f;
			}
			else {
				Projectile.velocity *= 0.9f;
			}
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.6f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(14f, 14f), W5.DustOf(Style), Vector2.Zero, 100, default, 1f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] < Projectile.ai[2]) {
				return;
			}
			NPC t = W5.ClosestExcept(Projectile.Center, 400f, -1);
			if (t == null) {
				return;
			}
			Projectile.localAI[0] = 0;
			var src = Projectile.GetSource_FromThis();
			switch (Kind) {
				case 0:
				case 3:
					Projectile.NewProjectile(src, Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f, ModContent.ProjectileType<CardBolt>(),
						Projectile.damage, 2f, Projectile.owner, (int)Style, 0, 0f);
					break;
				case 1:
					W5.Beam(src, t.Center - new Vector2(Main.rand.NextFloat(-40f, 40f), 600f), t.Center, Projectile.damage, Projectile.owner, Style, DamageClass.Generic, 14);
					break;
				case 2:
					W5.Beam(src, Projectile.Center, t.Center, Projectile.damage, Projectile.owner, Style, DamageClass.Generic, 8);
					break;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, W5.ColorOf(Style));
			return false;
		}
	}

	/// <summary>Spell card mine. ai[0] = style, ai[1] = burst radius in pixels. Arms after 0.5s; bursts when an enemy comes within 3 tiles.</summary>
	public class CardMine : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 1800;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity.Y += 0.3f;
			Projectile.velocity.X *= 0.97f;
			if (++Projectile.localAI[0] > 30 && Main.GameUpdateCount % 30 == 0) {
				Dust.NewDustPerfect(Projectile.Center, W5.DustOf(Style), new Vector2(0f, -1f), 100, default, 1.2f).noGravity = true;
			}
			if (Projectile.localAI[0] > 30 && W5.ClosestExcept(Projectile.Center, 48f, -1) != null) {
				Projectile.Kill();
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer && timeLeft > 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[1], Projectile.damage, 5f, Projectile.owner, Style, DamageClass.Generic);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, W5.ColorOf(Style) * (Projectile.localAI[0] > 30 ? 1f : 0.5f));
			return false;
		}
	}

	/// <summary>Spell card spirit: hunts the nearest enemy within 40 tiles and dashes through it. ai[0] = style.</summary>
	public class CardSpirit : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
			Projectile.timeLeft = 480;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			NPC t = W5.ClosestExcept(Projectile.Center, 640f, -1);
			Vector2 goal = t != null ? t.Center : owner.Center + new Vector2(0f, -60f);
			float speed = t != null ? 14f : 8f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (goal - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed, 0.07f);
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, W5.DustOf(Style), -Projectile.velocity * 0.2f, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, W5.ColorOf(Style));
			return false;
		}
	}

	/// <summary>Spell card tornado: drifts forward, drags non-boss enemies in and up, and grinds everything it touches. ai[0] = style.</summary>
	public class CardTornado : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 140;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && !n.boss && n.knockBackResist > 0f && n.DistanceSQ(Projectile.Center) < 160f * 160f) {
					n.velocity.X = MathHelper.Lerp(n.velocity.X, (Projectile.Center.X - n.Center.X) * 0.08f + Projectile.velocity.X, 0.15f);
					n.velocity.Y = MathHelper.Lerp(n.velocity.Y, -3f, 0.1f);
				}
			}
			for (int i = 0; i < 3; i++) {
				float h = Main.rand.NextFloat();
				float w = 10f + h * 30f;
				Vector2 at = Projectile.Bottom + new Vector2((float)System.Math.Sin(Main.GameUpdateCount * 0.3f + h * 9f) * w, -h * Projectile.height);
				Dust.NewDustPerfect(at, W5.DustOf(Style), new Vector2(0f, -1f), 100, default, 1.3f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>
	/// Spell card wall: a line centred on the projectile. ai[0] = style, ai[1] = length in pixels, ai[2] = angle.
	/// Destroys enemy projectiles that touch it and hurts enemies that touch it.
	/// </summary>
	public class CardWall : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];
		Vector2 Half => Projectile.ai[2].ToRotationVector2() * Projectile.ai[1] / 2f;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
			Projectile.timeLeft = 480;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Vector2 a = Projectile.Center - Half, b = Projectile.Center + Half;
			float point = 0f;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.hostile && p.damage > 0 && Collision.CheckAABBvLineCollision(p.position, p.Size, a, b, 16f, ref point)) {
					p.Kill();
				}
			}
			for (int i = 0; i < 4; i++) {
				Dust.NewDustPerfect(Vector2.Lerp(a, b, Main.rand.NextFloat()), W5.DustOf(Style), Vector2.Zero, 100, default, 1.2f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.5f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - Half, Projectile.Center + Half, 16f, ref point);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) {
			W5.DrawLine(Projectile.Center - Half, Projectile.Center + Half, W5.ColorOf(Style) * 0.8f, 6f);
			return false;
		}
	}
}
