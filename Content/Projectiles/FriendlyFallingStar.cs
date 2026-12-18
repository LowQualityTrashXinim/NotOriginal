using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Falling star aimed at a point. The spawner sets DamageType.</summary>
	public class FriendlyFallingStar : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust, Main.rand.NextVector2Circular(3, 3), 0, default, 1f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.5f, 0.06f);
			return false;
		}

		/// <summary>Drops a star from above onto <paramref name="target"/>. Owner's client only.</summary>
		public static void CallOn(Terraria.DataStructures.IEntitySource source, Vector2 target, int damage, int owner, DamageClass damageClass) {
			if (owner != Main.myPlayer) {
				return;
			}
			Vector2 start = target + new Vector2(Main.rand.NextFloat(-200f, 200f), -600f);
			Vector2 vel = (target - start).SafeNormalize(Vector2.UnitY) * 18f;
			Projectile p = Projectile.NewProjectileDirect(source, start, vel, ModContent.ProjectileType<FriendlyFallingStar>(), damage, 2f, owner);
			p.DamageType = damageClass;
		}
	}
}
