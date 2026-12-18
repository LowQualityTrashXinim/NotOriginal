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

namespace NotOriginal.Common.Utilities
{
	/// <summary>Small shared draw/size helpers for this batch.</summary>
	internal static class R2
	{
		public static void Glow(Projectile p, Color c, float scale = 1f) {
			Texture2D tex = TextureAssets.Projectile[p.type].Value;
			int frames = Main.projFrames[p.type];
			Rectangle src = tex.Frame(1, frames, 0, p.frame);
			Vector2 pos = p.Center - Main.screenPosition + new Vector2(0, p.gfxOffY);
			Main.EntitySpriteDraw(tex, pos, src, c with { A = 0 } * 0.5f * p.Opacity, p.rotation, src.Size() / 2f, p.scale * scale * 1.25f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, src, Color.White * p.Opacity, p.rotation, src.Size() / 2f, p.scale * scale, SpriteEffects.None, 0);
		}

		public static Projectile Spawn(Projectile from, Vector2 at, Vector2 vel, int type, int damage, float kb = 0f, float ai0 = 0, float ai1 = 0, float ai2 = 0) {
			Projectile p = Projectile.NewProjectileDirect(from.GetSource_FromThis(), at, vel, type, damage, kb, from.owner, ai0, ai1, ai2);
			p.DamageType = from.DamageType;
			return p;
		}

		/// <summary>Kill the oldest of this owner's projectiles of a type when there are already <paramref name="max"/>.</summary>
		public static void Cap(int owner, int type, int max) {
			Projectile oldest = null;
			int n = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == owner) {
					n++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (n >= max) {
				oldest?.Kill();
			}
		}
	}
}
