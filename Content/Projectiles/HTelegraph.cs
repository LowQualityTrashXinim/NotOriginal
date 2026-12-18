using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// A harmless warning line. ai[0] = angle, ai[1] = colour, ai[2] = NPC to follow + 1.
	/// velocity = (lifetime in ticks, length). It brightens as it runs out.
	/// </summary>
	public class HTelegraph : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.hostile = false;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			int follow = (int)Projectile.ai[2] - 1;
			if (follow >= 0 && follow < Main.maxNPCs && Main.npc[follow].active) {
				Projectile.Center = Main.npc[follow].Center;
			}
			if (++Projectile.localAI[0] >= Math.Max(1f, Projectile.velocity.X)) {
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) {
			float t = Projectile.localAI[0] / Math.Max(1f, Projectile.velocity.X);
			Vector2 end = Projectile.Center + Projectile.ai[0].ToRotationVector2() * Projectile.velocity.Y;
			Color c = HColor.Of(Projectile.ai[1]);
			c.A = 0;
			float flicker = t > 0.75f && (int)(Projectile.localAI[0] / 3) % 2 == 0 ? 1.4f : 1f;
			W5.DrawLine(Projectile.Center, end, c * (0.2f + 0.45f * t) * flicker, 2f + 3f * t);
			return false;
		}
	}
}
