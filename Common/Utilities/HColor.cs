using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Utilities
{
	/// <summary>Shared colours for wave 6 hostile projectiles, picked by index.</summary>
	public static class HColor
	{
		public const int Earth = 0, Wisp = 1, Leaf = 2, Steel = 3, Brass = 4, Petal = 5, Sand = 6, Eclipse = 7, Star = 8, Holy = 9, Blood = 10, Ink = 11, Ice = 12;

		private static readonly Color[] colors = {
			new Color(190, 140, 90), new Color(120, 255, 220), new Color(130, 230, 90), new Color(220, 225, 240), new Color(255, 190, 80),
			new Color(255, 140, 200), new Color(255, 215, 120), new Color(170, 90, 255), new Color(140, 220, 255), new Color(255, 245, 200),
			new Color(255, 70, 70), new Color(130, 90, 200), new Color(170, 230, 255),
		};

		public static Color Of(float index) => colors[Math.Clamp((int)index, 0, colors.Length - 1)];

		/// <summary>Draws a glowing, tinted copy of a projectile's texture with a white core.</summary>
		public static void DrawGlow(Projectile p, Color c, float coreScale = 0.6f) {
			Texture2D tex = TextureAssets.Projectile[p.type].Value;
			Vector2 pos = p.Center - Main.screenPosition;
			Color glow = c;
			glow.A = 0;
			for (int k = p.oldPos.Length - 1; k >= 0; k--) {
				if (p.oldPos[k] == Vector2.Zero) {
					continue;
				}
				float t = 1f - k / (float)p.oldPos.Length;
				Main.EntitySpriteDraw(tex, p.oldPos[k] + p.Size / 2f - Main.screenPosition, null, glow * 0.35f * t * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * t, SpriteEffects.None, 0);
			}
			Main.EntitySpriteDraw(tex, pos, null, glow * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * 1.3f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, new Color(255, 255, 255, 0) * p.Opacity, p.rotation, tex.Size() / 2f, p.scale * coreScale, SpriteEffects.None, 0);
		}
	}
}
