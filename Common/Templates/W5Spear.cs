using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared spear thrust, the same motion as the Prism Lance. ai[2] = 1 makes it a mirrored, see-through copy.</summary>
	public abstract class W5Spear : ModProjectile
	{
		protected virtual float MinReach => 28f;
		protected virtual float MaxReach => 110f;
		protected bool Mirrored => Projectile.ai[2] == 1f;

		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.Spear);
		}

		public override bool PreAI() {
			Player player = Main.player[Projectile.owner];
			int duration = player.itemAnimationMax;
			if (!Mirrored) {
				player.heldProj = Projectile.whoAmI;
			}
			if (Projectile.timeLeft > duration) {
				Projectile.timeLeft = duration;
			}
			Projectile.velocity = Vector2.Normalize(Projectile.velocity);
			float half = duration * 0.5f;
			float progress = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
			Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * MinReach, Projectile.velocity * MaxReach, progress);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f));
			ExtraAI(player);
			return false;
		}

		protected virtual void ExtraAI(Player player) { }

		public override Color? GetAlpha(Color lightColor) => Mirrored ? new Color(200, 220, 255, 100) * 0.7f : null;
	}
}
