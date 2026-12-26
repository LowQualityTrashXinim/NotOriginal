using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Dropped by Crystallize. ai[0] = the element, ai[1] = shield points. Flies to you when you come near and gives the shield for 15 seconds.</summary>
	public class ElementShard : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.timeLeft = 900;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;
		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.velocity.X *= 0.8f;
			return false;
		}

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			float far = p.Distance(Projectile.Center);
			if (p.dead || ++Projectile.localAI[0] < 20 || far > 160f) {
				Projectile.velocity.Y = Math.Min(8f, Projectile.velocity.Y + 0.25f);
				return;
			}
			Projectile.tileCollide = false;
			Projectile.velocity = (p.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f;
			if (far > 20f || Projectile.owner != Main.myPlayer) return;
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			e.Shield((int)Projectile.ai[1], 900);
			e.ShardTaken();
			e.Artifacts.OnShard((Element)(int)Projectile.ai[0]);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f }, p.Center);
			Projectile.Kill();
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Color c = ElementInfo.ColorOf((Element)(int)Projectile.ai[0]);
			float bob = (float)Math.Sin(Main.GameUpdateCount * 0.08f) * 2f;
			Main.EntitySpriteDraw(tex, Projectile.Center + new Vector2(0f, bob) - Main.screenPosition, null, Color.Lerp(c, Color.White, 0.2f), 0f, tex.Size() / 2f, 1f, SpriteEffects.None);
			return false;
		}
	}
}
