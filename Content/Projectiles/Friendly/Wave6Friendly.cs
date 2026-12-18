using System;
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
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>
	/// General friendly bolt for wave 6 weapons. Takes its damage class from the item or projectile that spawned it.
	/// ai[0] = colour (<see cref="HColor"/>), ai[1] = behaviour, ai[2] = split count on death (small homing shards).
	/// Behaviours: 0 straight, 1 homing, 2 gravity, 3 accelerating, 4 feint (slow down, then dash at the nearest enemy),
	/// 5 rewind (flies back along its path after 35 ticks, able to hit again), 6 blink (vanishes, then reappears behind the nearest enemy).
	/// </summary>
	public class FOrb : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Item != null) {
				Projectile.DamageType = use.Item.DamageType;
			}
			else if (source is EntitySource_Parent { Entity: Projectile parent }) {
				Projectile.DamageType = parent.DamageType;
			}
		}

		protected int Behaviour => (int)Projectile.ai[1];

		public override void AI() {
			Projectile.localAI[0]++;
			float t = Projectile.localAI[0];
			switch (Behaviour) {
				case 1: {
					NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 420f);
					if (target != null && t > 8) {
						float speed = Math.Max(6f, Projectile.velocity.Length());
						Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed, 0.08f);
					}
					break;
				}
				case 2:
					Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
					break;
				case 3:
					if (Projectile.velocity.Length() < 24f) {
						Projectile.velocity *= 1.04f;
					}
					break;
				case 4:
					if (t < 22) {
						Projectile.velocity *= 0.9f;
					}
					else if (t == 22 && Projectile.owner == Main.myPlayer) {
						NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
						Vector2 dir = target != null ? (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) : Projectile.velocity.SafeNormalize(Vector2.UnitX);
						Projectile.velocity = dir * 20f;
						Projectile.netUpdate = true;
					}
					break;
				case 5:
					if (t == 35) {
						Projectile.velocity = -Projectile.velocity;
						for (int i = 0; i < Main.maxNPCs; i++) {
							Projectile.localNPCImmunity[i] = 0;
						}
					}
					break;
				case 6:
					if (t < 10) {
						Projectile.Opacity = 1f - t / 10f;
					}
					else if (t == 12 && Projectile.owner == Main.myPlayer) {
						NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 900f);
						if (target != null) {
							Vector2 behind = target.Center + (target.Center - Main.player[Projectile.owner].Center).SafeNormalize(Vector2.UnitX) * 90f;
							Projectile.Center = behind;
							Projectile.velocity = (target.Center - behind).SafeNormalize(Vector2.UnitX) * 16f;
							Projectile.netUpdate = true;
						}
					}
					else if (t > 12) {
						Projectile.Opacity = Math.Min(1f, Projectile.Opacity + 0.2f);
					}
					break;
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, HColor.Of(Projectile.ai[0]).ToVector3() * 0.35f);
		}

		public override bool? CanDamage() => Behaviour == 6 && Projectile.localAI[0] < 12 ? false : null;

		public override void OnKill(int timeLeft) {
			int split = (int)Projectile.ai[2];
			if (split > 0 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < split; i++) {
					Vector2 v = (MathHelper.TwoPi * i / split + Main.rand.NextFloat(0.4f)).ToRotationVector2() * 7f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<FShard>(),
						Math.Max(1, Projectile.damage / 2), 0f, Projectile.owner, Projectile.ai[0], 1);
					p.DamageType = Projectile.DamageType;
					p.scale = 0.7f;
					p.timeLeft = 60;
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(3f, 3f), 100, HColor.Of(Projectile.ai[0]), 0.9f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, HColor.Of(Projectile.ai[0]));
			return false;
		}
	}

	/// <summary>Pointed version of <see cref="FOrb"/>, facing its direction of travel.</summary>
	public class FShard : FOrb
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HShard";

		public override void AI() {
			base.AI();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}
	}

	/// <summary>Friendly shockwave that runs along the ground. ai[0] = colour. The spawner sets DamageType.</summary>
	public class FWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HWave";

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = 0f;
			if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Bottom.Y - 8f, out float ground)) {
				Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Grass, 0, -3f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, HColor.Of(Projectile.ai[0]), 0.6f) * Projectile.Opacity, 0f,
				tex.Size() / 2f, 1f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>A burst that goes off after ai[0] ticks. ai[1] = radius, ai[2] = <see cref="W5Style"/>. The spawner sets DamageType.</summary>
	public class DelayedBurst : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			W5Style style = (W5Style)(int)Projectile.ai[2];
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(Projectile.ai[1], Projectile.ai[1]);
				Dust.NewDustPerfect(Projectile.Center + off, W5.DustOf(style), -off * 0.02f, 100, default, 0.9f).noGravity = true;
			}
			if (Projectile.localAI[0] >= Projectile.ai[0]) {
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.ai[1], Projectile.damage, 3f, Projectile.owner, style, Projectile.DamageType);
				}
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>Thornspitter's thorn bush: grows where a seed lands and pricks anything inside it.</summary>
	public class ThornBush : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 240 - Projectile.timeLeft) / 10f);
			// Every half second, lash a vine to each nearby bush of the same owner (each pair once: lower index to higher).
			if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 30 == 0) {
				foreach (Projectile other in Main.ActiveProjectiles) {
					if (other.type == Type && other.owner == Projectile.owner && other.whoAmI > Projectile.whoAmI
						&& Vector2.Distance(other.Center, Projectile.Center) < 260f) {
						W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, other.Center, Projectile.damage, Projectile.owner, W5Style.Leaf, DamageClass.Ranged, 12);
					}
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}


	/// <summary>Gearsaw: a thrown gear that grinds through enemies and comes back.</summary>
	public class GearsawProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 8;
		}

		public override void PostAI() {
			Projectile.rotation += 0.4f;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Copper, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}






}
