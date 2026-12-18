using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>A ring of light that widens to ai[0] px, hitting everything it sweeps over once.</summary>
	public class HymnRing : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		private float Radius => Projectile.ai[0] * (1f - Projectile.timeLeft / 24f) + 10f;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float d = Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center));
			return d <= Radius;
		}

		public override void AI() => Projectile.Opacity = Projectile.timeLeft / 24f;

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float s = Radius * 2f / tex.Width;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 245, 200, 0) * Projectile.Opacity, 0f, tex.Size() / 2f, s, SpriteEffects.None, 0);
			return false;
		}
	}
}
