using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Breadcrumb Potion crumb: glows for two minutes.</summary>
	public class Breadcrumb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 7200;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			float fade = Math.Min(1f, Projectile.timeLeft / 600f);
			Lighting.AddLight(Projectile.Center, 0.45f * fade, 0.35f * fade, 0.15f * fade);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 170, 200) * Math.Min(1f, Projectile.timeLeft / 600f);
	}
}
