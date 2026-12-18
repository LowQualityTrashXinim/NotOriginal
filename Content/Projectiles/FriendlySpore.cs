using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Small glowing spore bullet (Shroomshot burst, Glowcap minion).</summary>
	public class FriendlySpore : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Gloomcap/SporeBullet";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
