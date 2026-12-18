using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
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
