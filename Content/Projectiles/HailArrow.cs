using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Hailstorm Repeater arrow: frostburns and splits into 3 ice shards on hit.</summary>
	public class HailArrow : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.04f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.IceTorch, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Frostburn, 180);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Vector2 vel = Projectile.velocity.RotatedBy(i * 0.5f) * 0.45f;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<FriendlyIceShard>(),
					(int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
				p.DamageType = DamageClass.Ranged;
			}
		}
	}
}
