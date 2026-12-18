using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A small whirlpool that drags non-boss enemies inward and grinds them.</summary>
	public class Whirlpool : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 70;
			Projectile.height = 70;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.rotation -= 0.25f;
			Projectile.frame = (int)(Projectile.timeLeft / 5) % 3;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 100 - Projectile.timeLeft) / 12f);
			W5Pull.PullNonBosses(Projectile.Center, 170f, 2.2f);
			if (Main.rand.NextBool(2)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(40f, 40f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.DungeonWater, off.RotatedBy(1.4f) * 0.08f, 100, default, 1.1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.4f) * 0.85f * Projectile.Opacity;
	}
}
