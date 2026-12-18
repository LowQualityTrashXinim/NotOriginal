using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Seed fired by the Sproutling minion.</summary>
	public class SproutSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation += 0.25f;
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GreenFairy, 0, 0, 120, default, 0.7f).noGravity = true;
			}
		}
	}
}
