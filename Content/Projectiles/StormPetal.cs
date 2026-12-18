using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Petalstorm: a petal that spirals out from the swing, then seeks enemies. Hits build the bloom meter.</summary>
	public class StormPetal : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] < 18) {
				Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0] * 0.12f) * 0.97f;
			}
			else {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.1f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.3f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.petalBloom = Math.Min(Wave6WeaponPlayer.BloomMax, w.petalBloom + 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.1f);
			return false;
		}
	}
}
