using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// Spell card bolt. ai[0] = <see cref="W5Style"/>, ai[1] = behaviour (0 straight, 1 homing, 2 gravity, 3 accelerating),
	/// ai[2] = burst radius in pixels on death (0 = none). Damage is generic; the burst deals the bolt's damage.
	/// </summary>
	public class CardBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		W5Style Style => (W5Style)(int)Projectile.ai[0];

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			switch ((int)Projectile.ai[1]) {
				case 1: {
					NPC t = W5.ClosestExcept(Projectile.Center, 600f, -1);
					if (t != null && Projectile.localAI[0] > 8) {
						float speed = Projectile.velocity.Length();
						Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * speed, 0.08f);
					}
					break;
				}
				case 2:
					Projectile.velocity.Y += 0.25f;
					break;
				case 3:
					if (Projectile.velocity.Length() < 26f) {
						Projectile.velocity *= 1.04f;
					}
					break;
			}
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.5f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center, W5.DustOf(Style), -Projectile.velocity * 0.2f, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[2] > 0f && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[2], Projectile.damage, 3f, Projectile.owner, Style, DamageClass.Generic);
			}
			for (int i = 0; i < 10; i++) {
				Dust.NewDustPerfect(Projectile.Center, W5.DustOf(Style), Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, W5.ColorOf(Style));
			return false;
		}
	}

	/// <summary>
	/// Spell card bolt that circles its owner. ai[0] = style, ai[1] = start angle, ai[2] = orbit radius in pixels.
	/// </summary>
	public class CardOrbiter : ModProjectile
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
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead) {
				Projectile.Kill();
				return;
			}
			float angle = Projectile.ai[1] + Main.GameUpdateCount * 0.08f;
			Projectile.Center = owner.Center + angle.ToRotationVector2() * Projectile.ai[2];
			Projectile.velocity = Vector2.Zero;
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.5f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, W5.ColorOf(Style));
			return false;
		}
	}

	/// <summary>
	/// Spell card field. ai[0] = <see cref="CardField.Kind"/>, ai[1] = radius in pixels, ai[2] = power (meaning depends on kind).
	/// The field itself never deals contact damage; damaging kinds strike with bursts every 0.5s.
	/// </summary>
	public class CardField : ModProjectile
	{
		public enum Kind { Heal, Damage, Vampire, Ward, Frost, Pull, Sanctuary, Poison }

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";
		Kind K => (Kind)(int)Projectile.ai[0];
		float Radius => Projectile.ai[1];

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = false;
			Projectile.hostile = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool? CanDamage() => false;

		W5Style Style => K switch {
			Kind.Heal => W5Style.Petal,
			Kind.Damage => W5Style.Light,
			Kind.Vampire => W5Style.Fire,
			Kind.Ward => W5Style.Steel,
			Kind.Frost => W5Style.Ice,
			Kind.Pull => W5Style.Void,
			Kind.Sanctuary => W5Style.Lunar,
			_ => W5Style.Spore,
		};

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Player owner = Main.player[Projectile.owner];
			Projectile.localAI[0]++;
			int t = (int)Projectile.localAI[0];
			bool ownerInside = owner.active && !owner.dead && owner.DistanceSQ(Projectile.Center) < Radius * Radius;

			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 4; i++) {
					Vector2 at = Projectile.Center + Main.rand.NextVector2CircularEdge(Radius, Radius);
					Dust.NewDustPerfect(at, W5.DustOf(Style), Vector2.Zero, 120, default, 1f).noGravity = true;
				}
			}
			switch (K) {
				case Kind.Heal:
					if (ownerInside && t % 60 == 0 && Projectile.owner == Main.myPlayer) {
						owner.Heal((int)Projectile.ai[2]);
					}
					break;
				case Kind.Sanctuary:
					if (ownerInside) {
						owner.GetModPlayer<CardPlayer>().sanctuary = 2;
					}
					break;
				case Kind.Ward:
					foreach (Projectile p in Main.ActiveProjectiles) {
						if (p.hostile && p.damage > 0 && p.DistanceSQ(Projectile.Center) < Radius * Radius) {
							p.Kill();
						}
					}
					break;
				case Kind.Pull:
					foreach (NPC n in Main.ActiveNPCs) {
						if (n.CanBeChasedBy() && !n.boss && n.knockBackResist > 0f && n.DistanceSQ(Projectile.Center) < Radius * Radius * 4f) {
							n.velocity = Vector2.Lerp(n.velocity, (Projectile.Center - n.Center).SafeNormalize(Vector2.Zero) * 6f, 0.1f);
						}
					}
					break;
			}
			if (Projectile.owner != Main.myPlayer || t % 30 != 0) {
				return;
			}
			int damage = (int)Projectile.ai[2];
			switch (K) {
				case Kind.Damage:
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Radius, damage, 1f, Projectile.owner, Style, DamageClass.Generic);
					break;
				case Kind.Vampire: {
					bool any = false;
					foreach (NPC n in Main.ActiveNPCs) {
						if (n.CanBeChasedBy() && n.DistanceSQ(Projectile.Center) < Radius * Radius) {
							any = true;
							break;
						}
					}
					if (any) {
						W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Radius, damage, 0f, Projectile.owner, Style, DamageClass.Generic);
						if (ownerInside) {
							owner.Heal(System.Math.Max(1, damage / 4));
						}
					}
					break;
				}
				case Kind.Frost:
					foreach (NPC n in Main.ActiveNPCs) {
						if (n.CanBeChasedBy() && n.DistanceSQ(Projectile.Center) < Radius * Radius) {
							n.AddBuff(ModContent.BuffType<Chilled>(), 60);
						}
					}
					break;
				case Kind.Poison:
					foreach (NPC n in Main.ActiveNPCs) {
						if (n.CanBeChasedBy() && n.DistanceSQ(Projectile.Center) < Radius * Radius) {
							n.AddBuff(BuffID.Poisoned, 120);
							n.AddBuff(BuffID.Venom, 60);
						}
					}
					break;
			}
		}

		public override void OnKill(int timeLeft) {
			if (K == Kind.Pull && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Radius * 1.5f, (int)Projectile.ai[2], 4f, Projectile.owner, W5Style.Void, DamageClass.Generic);
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
