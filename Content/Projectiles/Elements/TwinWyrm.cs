using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Twin Wyrm Vow's burst: a small dragon for 20 seconds. The white one burns a crowd, the dark one a single enemy.</summary>
	public class TwinWyrm : ArmEntity
	{
		protected override int Life => 1200;
		/// <summary>Which of the two it is: also its frame.</summary>
		public bool dark;
		int fresh = 10;

		protected override void Step(Player p, int t) {
			Follow(p, 52f, -56f, 0.1f);
			var near = Near(p.Center, 32f);
			if (near.Count > 0) Projectile.spriteDirection = near[0].Center.X > Projectile.Center.X ? 1 : -1;
			if (t % 75 != 0 || near.Count == 0) return;
			float mult = (dark ? 1.35f : 0.75f) * (fresh-- > 0 ? 1.3f : 1f) + (Star(1) ? 0.3f : 0f);
			BlastAt(near[0].Center, dark ? 2f : 7f, mult, 2f);
			SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.5f }, Projectile.Center);
			if (!dark) foreach (NPC n in Near(near[0].Center, 7f)) if (ElementNPC.Of(n).Has(Element.Fire)) Weaken(n, Element.Fire, 240);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (dark) {
				e.reaction[(int)Reaction.Vaporize] += 0.35f;
				e.reaction[(int)Reaction.Melt] += 0.35f;
			}
			if (Star(2)) e.element[(int)Element.Fire] += 0.3f;
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			Rectangle frame = new(0, dark ? tex.Height / 2 : 0, tex.Width, tex.Height / 2);
			Main.EntitySpriteDraw(tex, Projectile.Center + new Vector2(0f, 3f * (float)Math.Sin(Main.GameUpdateCount * 0.07f)) - Main.screenPosition, frame, Color.Lerp(lightColor, Color.White, 0.6f), 0f, frame.Size() / 2f, 1f, Projectile.spriteDirection < 0 ? Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipHorizontally : Microsoft.Xna.Framework.Graphics.SpriteEffects.None);
			return false;
		}
	}
}
