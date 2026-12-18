using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Seedling Pouch sapling. Shoots seeds at nearby enemies and withers when its owner walks away.</summary>
	public class SaplingTurret : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 28;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = true;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			bool keep = owner.active && !owner.dead && owner.GetModPlayer<AccessoryPlayer>().seedlingPouch
				&& Vector2.Distance(owner.Center, Projectile.Center) < 140f;
			if (keep) {
				Projectile.timeLeft = 2;
			}
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 8f);
			Projectile.ai[0]++;
			Projectile.scale = System.Math.Min(1f, Projectile.ai[0] / 20f);
			if (Projectile.ai[0] >= 40 && Projectile.owner == Main.myPlayer) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f, true);
				if (target != null) {
					Projectile.ai[0] = 20;
					Vector2 vel = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX) * 10f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, vel, ModContent.ProjectileType<SproutSeed>(),
						Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Generic;
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.4f }, Projectile.Center);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
		}
	}
}
