using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Magpie Feather coin shard. ai[0] = coin tier 1-4 (copper to platinum), used for the frame.</summary>
	public class CoinShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.frame = Math.Clamp((int)Projectile.ai[0] - 1, 0, 3);
			Projectile.rotation += 0.3f;
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.08f);
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.CoinPickup with { Volume = 0.4f }, Projectile.Center);
		}
	}
}
