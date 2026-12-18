using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// A line between two star nodes. Center = start, (ai[0], ai[1]) = end. Shows a faint warning, then burns for a moment.
	/// </summary>
	public class StarLink : ModProjectile
	{
		public const int Warning = 50;
		private const int Active = 30;
		private ref float Timer => ref Projectile.localAI[0];
		private Vector2 End => new Vector2(Projectile.ai[0], Projectile.ai[1]);

		public override string Texture => "NotOriginal/Content/Projectiles/InkLine";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Warning + Active;
		}

		public override void AI() {
			Timer++;
			Projectile.velocity = Vector2.Zero;
			if (Main.netMode != NetmodeID.Server && Timer < Warning && Timer % 10 == 1) {
				// node sparkles at both ends
				foreach (Vector2 p in new[] { Projectile.Center, End }) {
					Dust.NewDustPerfect(p, DustID.YellowStarDust, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f).noGravity = true;
				}
			}
			if (Timer == Warning) {
				SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Timer >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 16f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 diff = End - Projectile.Center;
			bool active = Timer >= Warning;
			float width = active ? 14f : 2f;
			float alpha = active ? 1f - (Timer - Warning) / Active * 0.6f : 0.3f;
			Vector2 scale = new Vector2(diff.Length() / tex.Width, width / tex.Height);
			// ai[2] == 1: the Refractor's prismatic laser (colour shifts along the beam); otherwise the Herald's gold.
			Color color = Projectile.ai[2] == 1f ? Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.5f + Projectile.whoAmI * 0.13f) % 1f, 0.8f, 0.75f) : new Color(255, 230, 140);
			color.A = 0;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, color * alpha, diff.ToRotation(),
				new Vector2(0, tex.Height / 2f), scale, SpriteEffects.None, 0);
			return false;
		}
	}
}
