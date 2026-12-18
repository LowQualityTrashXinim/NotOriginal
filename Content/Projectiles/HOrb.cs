using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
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
}
