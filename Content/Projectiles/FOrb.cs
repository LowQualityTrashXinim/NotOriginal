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

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// General friendly bolt for wave 6 weapons. Takes its damage class from the item or projectile that spawned it.
	/// ai[0] = colour (<see cref="HColor"/>), ai[1] = behaviour, ai[2] = split count on death (small homing shards).
	/// Behaviours: 0 straight, 1 homing, 2 gravity, 3 accelerating, 4 feint (slow down, then dash at the nearest enemy),
	/// 5 rewind (flies back along its path after 35 ticks, able to hit again), 6 blink (vanishes, then reappears behind the nearest enemy).
	/// </summary>
	public class FOrb : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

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
}
