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
	/// Rimeheart's sweeping beam, anchored to the boss. ai[0] = start angle, ai[1] = NPC index, ai[2] = turn speed (radians/tick).
	/// </summary>
	public class FrostBeam : ModProjectile
	{
		public const int Warning = 45;
		public const int Active = 150;
		private const float Length = 1500f;
		private ref float Timer => ref Projectile.localAI[0];
		private float Angle => Projectile.ai[0] + System.Math.Max(0f, Timer - Warning) * Projectile.ai[2];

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
			int npc = (int)Projectile.ai[1];
			if (npc < 0 || npc >= Main.maxNPCs || !Main.npc[npc].active) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = Main.npc[npc].Center;
			Projectile.velocity = Vector2.Zero;
			if (Timer == Warning) {
				SoundEngine.PlaySound(SoundID.Item72 with { Pitch = -0.4f }, Projectile.Center);
			}
		}

		public override bool CanHitPlayer(Player target) => Timer >= Warning;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			Vector2 end = Projectile.Center + Angle.ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 20f, ref point);
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.Frostburn, 180);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			bool active = Timer >= Warning;
			float width = active ? 20f : 3f;
			float alpha = active ? 0.9f : 0.2f + 0.3f * Timer / Warning;
			if (Projectile.timeLeft < 15) {
				alpha *= Projectile.timeLeft / 15f;
			}
			Vector2 scale = new Vector2(Length / tex.Width, width / tex.Height);
			Vector2 origin = new Vector2(0, tex.Height / 2f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(140, 220, 255, 0) * alpha, Angle, origin, scale, SpriteEffects.None, 0);
			if (active) {
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(240, 255, 255, 0) * alpha, Angle, origin, new Vector2(scale.X, scale.Y * 0.35f), SpriteEffects.None, 0);
			}
			return false;
		}
	}
}
