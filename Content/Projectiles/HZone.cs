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
	/// <summary>Marked circle that detonates. ai[0] = colour, ai[1] = radius, ai[2] = delay in ticks.</summary>
	public class HZone : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
		}

		private int Delay => Math.Max(10, (int)Projectile.ai[2]);

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] == Delay) {
				SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
				for (int i = 0; i < 24; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(Projectile.ai[1] / 14f, Projectile.ai[1] / 14f),
						100, HColor.Of(Projectile.ai[0]), 1.3f).noGravity = true;
				}
			}
			if (Projectile.localAI[0] > Delay + 8) {
				Projectile.Kill();
			}
		}

		public override bool CanHitPlayer(Player target) => Projectile.localAI[0] >= Delay && Projectile.localAI[0] <= Delay + 4;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Projectile.ai[1], targetHitbox);

		public override bool PreDraw(ref Color lightColor) {
			Color c = HColor.Of(Projectile.ai[0]);
			c.A = 0;
			float r = Projectile.ai[1];
			float t = Math.Min(1f, Projectile.localAI[0] / Delay);
			int segments = 40;
			for (int i = 0; i < segments; i++) {
				Vector2 a = Projectile.Center + (MathHelper.TwoPi * i / segments).ToRotationVector2() * r;
				Vector2 b = Projectile.Center + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * r;
				W5.DrawLine(a, b, c * (0.4f + 0.5f * t), 2f);
			}
			if (Projectile.localAI[0] < Delay) {
				Texture2D tex = TextureAssets.Projectile[Type].Value;
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c * 0.18f, 0f, tex.Size() / 2f, r * 2f * t / tex.Width, SpriteEffects.None, 0);
			}
			else {
				Texture2D tex = TextureAssets.Projectile[Type].Value;
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c * 0.7f, 0f, tex.Size() / 2f, r * 2f / tex.Width, SpriteEffects.None, 0);
			}
			return false;
		}
	}
}
