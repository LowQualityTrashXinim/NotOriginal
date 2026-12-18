using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>One shard of a Shatter Wall. Creeps in slowly while fading in (the warning), then speeds up.</summary>
	public class WallShard : ModProjectile
	{
		public const int WarningTicks = 40;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.alpha = 255;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] < WarningTicks) {
				Projectile.alpha = (int)MathHelper.Lerp(255, 80, Projectile.ai[0] / WarningTicks);
			}
			else if (Projectile.ai[0] == WarningTicks) {
				Projectile.alpha = 0;
				Projectile.velocity *= 8f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool CanHitPlayer(Player target) => Projectile.ai[0] >= WarningTicks;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f) * Projectile.Opacity;
	}
}
