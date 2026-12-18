using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Short-lived invisible hit at a point (used by Stormlink's lightning arc). The spawner sets DamageType.</summary>
	public class PointStrike : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/InkLine";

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
