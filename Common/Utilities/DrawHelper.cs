using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace NotOriginal.Common.Utilities
{
	public static class DrawHelper
	{
		/// <summary>Draws a projectile's afterimage trail from its oldPos cache, then the projectile itself.</summary>
		public static void DrawTrailAndSelf(Projectile proj, Color color, float trailOpacity = 0.5f, float scaleFalloff = 0.05f) {
			Texture2D tex = TextureAssets.Projectile[proj.type].Value;
			int frames = Main.projFrames[proj.type];
			int frameHeight = tex.Height / frames;
			Rectangle frame = new Rectangle(0, frameHeight * proj.frame, tex.Width, frameHeight);
			Vector2 origin = frame.Size() / 2f;
			SpriteEffects fx = proj.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

			for (int k = proj.oldPos.Length - 1; k >= 0; k--) {
				if (proj.oldPos[k] == Vector2.Zero) {
					continue;
				}
				float progress = (proj.oldPos.Length - k) / (float)proj.oldPos.Length;
				Vector2 pos = proj.oldPos[k] + proj.Size / 2f - Main.screenPosition + new Vector2(0f, proj.gfxOffY);
				float rot = proj.oldRot.Length > k ? proj.oldRot[k] : proj.rotation;
				Main.EntitySpriteDraw(tex, pos, frame, color * trailOpacity * progress * proj.Opacity, rot, origin, proj.scale * (1f - scaleFalloff * k), fx, 0);
			}
			Main.EntitySpriteDraw(tex, proj.Center - Main.screenPosition + new Vector2(0f, proj.gfxOffY), frame, color * proj.Opacity, proj.rotation, origin, proj.scale, fx, 0);
		}
	}
}
