using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// Lingering spore cloud. Used by Mycelium, the Spore Wand, the Sporeweave set and the Sporeburst Potion.
	/// The spawner sets DamageType. ai[0] = scale (0 means 1).
	/// </summary>
	public class FriendlySporeCloud : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Gloomcap/SporeCloud";

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
			Projectile.alpha = 255;
		}

		public override void AI() {
			// First tick on every client: apply the size passed in ai[0].
			if (Projectile.localAI[0] == 0f && Projectile.ai[0] > 0f) {
				Projectile.scale = Projectile.ai[0];
				Projectile.Resize((int)(40 * Projectile.scale), (int)(40 * Projectile.scale));
			}
			Projectile.localAI[0]++;
			Projectile.velocity *= 0.92f;
			Projectile.alpha = Projectile.localAI[0] < 10 ? (int)MathHelper.Lerp(255, 70, Projectile.localAI[0] / 10f)
				: Projectile.timeLeft < 20 ? (int)MathHelper.Lerp(255, 70, Projectile.timeLeft / 20f) : 70;
			Projectile.frame = (int)(Projectile.localAI[0] / 8) % 3;
			Projectile.rotation += 0.02f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.35f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(140, 200, 255), 0.6f) * Projectile.Opacity;
	}
}
