using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

// Weapon rework, batch 4: new projectiles for the wave 4 deepening pass.
namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Sap Flinger: a sticky puddle left where a glob lands. Slows (Sapped) and lightly damages what walks through it.</summary>
	public class SapPuddle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 70;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft / 30f, (240 - Projectile.timeLeft) / 8f));
			if (Main.rand.NextBool(10)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Honey, 0, -0.5f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Sapped>(), 120);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(230, 170, 70), 0.3f) * Projectile.Opacity;
	}
}
