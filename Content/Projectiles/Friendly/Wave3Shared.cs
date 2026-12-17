using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Falling ember. The spawner sets DamageType.</summary>
	public class FriendlyEmber : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HostileEmber";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.2f, 12f);
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}

	/// <summary>Small ice shard that chills. The spawner sets DamageType.</summary>
	public class FriendlyIceShard : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.12f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Chilled>(), 120);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}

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

	/// <summary>Short-lived invisible hit at a point (used by Stormlink's lightning arc). The spawner sets DamageType.</summary>
	public class PointStrike : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/InkLine";

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 3;
			Projectile.hide = true;
		}
	}
}
