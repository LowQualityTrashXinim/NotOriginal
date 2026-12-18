using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Expanding shockwave ring that hits every enemy it reaches once. Reverb Hammer.</summary>
	public class ReverbShockwave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";
		private const float MaxRadius = 170f;
		private float Radius => MaxRadius * (1f - Projectile.timeLeft / 18f);

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 c = Projectile.Center;
			Vector2 closest = new Vector2(MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom));
			return Vector2.Distance(c, closest) <= Radius;
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			float scale = Radius * 2f / tex.Width;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 220, 160, 0) * (Projectile.timeLeft / 18f), 0f, tex.Size() / 2f, scale, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}
	}
}
