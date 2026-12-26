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
	/// <summary>Encore of Tears' skill: three masks that play for 25 seconds, each at its own pace. They take a little life to play louder.</summary>
	public class StageMask : ArmEntity
	{
		protected override int Life => 1500;
		protected override int Size => 30;
		/// <summary>0 laughs quickly, 1 sighs, 2 weeps slowly and hard.</summary>
		public int role;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2((role - 1) * 44f, -70f + Math.Abs(role - 1) * 14f), 0.12f);
			int pace = role switch { 0 => 95, 1 => 190, _ => 300 };
			if ((t + role * 31) % pace != 0) return;
			var near = Near(p.Center, 30f);
			if (near.Count == 0) return;
			bool loud = p.statLife > p.statLifeMax2 / 2;
			if (loud) p.statLife -= Math.Max(1, p.statLifeMax2 / 80);
			BlastAt(near[role % near.Count].Center, role == 2 ? 6f : 4f, (role switch { 0 => 0.4f, 1 => 0.75f, _ => 1.4f }) * (loud ? 1.4f : 1f), 2f);
			ArmState s = p.GetModPlayer<ElementPlayer>().State(Tag.arm);
			if (!Star(4) || s.clock[4] > 0) return;
			s.clock[4] = 240;
			p.statMana = Math.Min(p.statManaMax2, p.statMana + 20);
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			Rectangle frame = new(0, role * tex.Height / 3, tex.Width, tex.Height / 3);
			Main.EntitySpriteDraw(tex, Projectile.Center + new Vector2(0f, 3f * (float)Math.Sin(Main.GameUpdateCount * 0.06f + role)) - Main.screenPosition, frame, Color.Lerp(lightColor, Color.White, 0.6f), 0f, frame.Size() / 2f, 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None);
			return false;
		}
	}
}
