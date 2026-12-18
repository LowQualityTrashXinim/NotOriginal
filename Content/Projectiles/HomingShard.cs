using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Homing shard released after attacks in the final phase. Homing stops after a while so it can be outrun.</summary>
	public class HomingShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/WallShard";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.scale = 0.8f;
		}

		public override void AI() {
			Projectile.ai[0]++;
			int target = (int)Projectile.ai[1];
			if (Projectile.ai[0] > 20 && Projectile.ai[0] < 90 && target >= 0 && target < Main.maxPlayers && Main.player[target].active && !Main.player[target].dead) {
				Vector2 desired = (Main.player[target].Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.04f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 160, 200, 80), 0.5f, 0.1f);
			return false;
		}
	}
}
