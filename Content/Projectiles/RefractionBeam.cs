using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Refraction Staff beam: very fast, bounces off walls up to 3 times, pierces 3 enemies.</summary>
	public class RefractionBeam : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/PrismBolt";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 24;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 600;
			Projectile.extraUpdates = 6;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 3) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y;
			}
			SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.3f, Pitch = 0.5f }, Projectile.Center);
			Projectile.damage = (int)(Projectile.damage * 1.25f);
			if (Projectile.owner == Main.myPlayer) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f, true);
				if (t != null) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f,
						ModContent.ProjectileType<FriendlyPrismBolt>(), Projectile.damage / 2, 1f, Projectile.owner, 0f, (int)Projectile.ai[0] % 3);
					p.DamageType = DamageClass.Magic;
				}
			}
			return false;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, Main.hslToRgb(Projectile.timeLeft * 0.01f % 1f, 0.8f, 0.6f).ToVector3() * 0.4f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.8f, 0.7f);
			c.A = 60;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.6f, 0.02f);
			return false;
		}
	}
}
