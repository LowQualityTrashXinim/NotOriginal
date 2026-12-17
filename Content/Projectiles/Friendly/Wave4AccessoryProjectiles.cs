using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Ant Colony Jar ant: scurries along the ground toward the nearest enemy and bites it.</summary>
	public class FriendlyAnt : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			// Hop over small steps.
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.Y = -4f;
				Projectile.velocity.X = oldVelocity.X;
			}
			return false;
		}

		public override void AI() {
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 400f);
			float dir = target != null ? System.Math.Sign(target.Center.X - Projectile.Center.X) : Projectile.direction;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, dir * 4f, 0.1f);
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.3f, 8f);
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.timeLeft / 5) % 2;
		}
	}

	/// <summary>Afterimage Potion: the afterimage you leave behind, which explodes a second later.</summary>
	public class AfterimageBlast : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 42;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = 0.3f + 0.4f * (float)System.Math.Abs(System.Math.Sin(Projectile.timeLeft * 0.3f));
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
			for (int i = 0; i < 25; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(6, 6), 0, default, 1.3f).noGravity = true;
			}
			if (Projectile.owner == Main.myPlayer) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ReverbShockwave>(),
					Projectile.damage, 5f, Projectile.owner);
				p.DamageType = DamageClass.Generic;
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(200, 170, 255) * Projectile.Opacity;
	}
}
