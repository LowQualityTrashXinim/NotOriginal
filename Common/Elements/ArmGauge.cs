using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace NotOriginal.Common.Elements
{
	/// <summary>Under you while an elemental weapon is out: skill charges on the first row, what the weapon saves up on the second.</summary>
	public class ArmGauge : ModSystem
	{
		public override void PostDrawTiles() {
			Player p = Main.LocalPlayer;
			if (Main.gameMenu || p.dead || p.ghost || p.GetModPlayer<ElementPlayer>().Held is not ElementalArm arm) return;
			ArmState s = p.GetModPlayer<ElementPlayer>().State(arm.Type);
			Color color = ElementInfo.ColorOf(arm.Element);
			Vector2 at = p.Bottom + new Vector2(0f, 14f + p.gfxOffY) - Main.screenPosition;
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			if (arm.Charges > 1) {
				Pips(at, Math.Max(0, arm.Charges - s.charges), arm.Charges, Color.White);
				at.Y += 10f;
			}
			(int now, int max) = arm.Gauge(p, s);
			if (max is > 0 and <= 7) Pips(at, Math.Min(now, max), max, color);
			else if (max > 7) Bar(at, now, max, color);
			Main.spriteBatch.End();
		}

		static void Box(Vector2 at, float w, float h, Color c) => Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X, (int)at.Y, (int)w, (int)h), c);

		static void Pips(Vector2 center, int now, int max, Color color) {
			float x = center.X - (max * 10f - 2f) / 2f;
			for (int i = 0; i < max; i++, x += 10f) {
				Box(new Vector2(x - 1f, center.Y - 1f), 10f, 8f, Color.Black * 0.6f);
				Box(new Vector2(x, center.Y), 8f, 6f, i < now ? color : color * 0.2f);
			}
		}

		static void Bar(Vector2 center, int now, int max, Color color) {
			Vector2 at = center - new Vector2(26f, 0f);
			Box(at - Vector2.One, 54f, 8f, Color.Black * 0.6f);
			Box(at, 52f * Math.Min(1f, now / (float)max), 6f, color);
			Terraria.Utils.DrawBorderString(Main.spriteBatch, now.ToString(), center + new Vector2(32f, -5f), Color.White, 0.7f);
		}
	}
}
