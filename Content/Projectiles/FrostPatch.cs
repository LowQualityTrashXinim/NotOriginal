using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Frostbite Spurs patch: chills enemies that walk through it. Deals no damage.</summary>
	public class FrostPatch : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 10;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 0.85f;
			if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 10 == 0) {
				Rectangle area = Projectile.Hitbox;
				area.Inflate(4, 12);
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.friendly && npc.Hitbox.Intersects(area)) {
						npc.AddBuff(ModContent.BuffType<Chilled>(), 120);
					}
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * Projectile.Opacity;
	}
}
