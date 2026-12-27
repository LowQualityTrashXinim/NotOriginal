using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Effects
{
	/// <summary>
	/// Behaves like vanilla gem dust without gravity, in any color. <see cref="DustArt.Draw"/> draws it, below projectiles, so it can't
	/// cover a hostile shot the way other dust does.
	/// </summary>
	public class LightDust : ModDust
	{
		public override void OnSpawn(Dust dust) => dust.noGravity = true;

		public override bool Update(Dust dust) {
			dust.position += dust.velocity;
			dust.rotation += dust.velocity.X * 0.5f;
			if (dust.fadeIn > 0f) {
				dust.scale += 0.03f;
				if (dust.scale > dust.fadeIn) dust.fadeIn = 0f;
			}
			else dust.scale -= 0.05f;
			dust.velocity *= 0.92f;
			if (dust.scale < 0.1f) dust.active = false;
			return false;
		}

		// Never black: the game removes dust it would draw in black.
		public override Color? GetAlpha(Dust dust, Color lightColor) => Color.White;
		public override bool PreDraw(Dust dust) => false;
	}

	/// <summary>
	/// Small crosses that hang in the air and drag a trail, for dark weapons. alpha is how much they shrink each tick, in thousandths,
	/// and fadeIn counts their age.
	/// </summary>
	public class CrossDust : ModDust
	{
		public override void OnSpawn(Dust dust) => dust.noGravity = true;

		public override bool Update(Dust dust) {
			dust.velocity *= 0.9f;
			dust.position += dust.velocity;
			dust.fadeIn++;
			dust.scale -= dust.alpha * 0.001f;
			if (dust.scale <= 0.05f) dust.active = false;
			return false;
		}

		public override Color? GetAlpha(Dust dust, Color lightColor) => Color.White;
		public override bool PreDraw(Dust dust) => false;
	}
}
