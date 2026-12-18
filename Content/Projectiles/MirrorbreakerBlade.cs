using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Mirrorbreaker's thrown blade. Hits call down mirror shards.</summary>
	public class MirrorbreakerBlade : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 45;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			Projectile.Opacity = Projectile.timeLeft < 10 ? Projectile.timeLeft / 10f : 1f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.75f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			MirrorShard.CallDown(Projectile.GetSource_FromThis(), target, (int)(Projectile.damage * 0.35f), Projectile.owner, DamageClass.Melee);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(235, 240, 255, 120), 0.4f, 0.04f);
			return false;
		}
	}
}
