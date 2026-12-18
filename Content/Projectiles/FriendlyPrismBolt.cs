using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Friendly coloured prism bolt. ai[1] = colour (0 red, 1 green, 2 blue). The spawner sets DamageType.</summary>
	public class FriendlyPrismBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/PrismBolt";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, PrismBolt.ColorOf(Projectile.ai[1]).ToVector3() * 0.4f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = PrismBolt.ColorOf(Projectile.ai[1]);
			c.A = 120;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.4f, 0.1f);
			return false;
		}
	}
}
