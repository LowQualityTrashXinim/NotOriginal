using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Mirage Longbow arrow: splits into two extra mirage arrows after a moment (ai[0] == 1 marks a copy).</summary>
	public class MirageArrow : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.velocity.Y += 0.05f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Projectile.ai[0] == 1f) {
				Projectile.Opacity = 0.7f;
			}
			if (Projectile.ai[0] == 0f && Projectile.localAI[0] == 20 && Projectile.owner == Main.myPlayer) {
				for (int i = -1; i <= 1; i += 2) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity.RotatedBy(i * 0.12f), Type,
						(int)(Projectile.damage * 0.5f), Projectile.knockBack * 0.5f, Projectile.owner, 1f);
				}
				for (int i = 0; i < 6; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 1f).noGravity = true;
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.3f) * Projectile.Opacity;
	}
}
