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
	/// <summary>Mirrored Syllogism: shows its mirrors. The weapon keeps count of them.</summary>
	public class MirrorRing : ArmEntity
	{
		protected override int Life => 60;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center;
			if (p.GetModPlayer<ElementPlayer>().State(Tag.arm).stacks > 0) Projectile.timeLeft = 21;
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			int count = Owner.GetModPlayer<ElementPlayer>().State(Tag.arm).stacks;
			for (int i = 0; i < count; i++) {
				float a = Main.GameUpdateCount * 0.03f + MathHelper.TwoPi * i / count;
				Vector2 at = Owner.Center + a.ToRotationVector2() * new Vector2(46f, 30f) - Main.screenPosition;
				Main.EntitySpriteDraw(tex, at, null, new Color(255, 255, 255, 160) * 0.85f, 0f, tex.Size() / 2f, 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None);
			}
			return false;
		}
	}
}
