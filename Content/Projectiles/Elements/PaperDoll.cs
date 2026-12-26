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
	/// <summary>Silken Shears' skill: a folded doll that cuts every 3 seconds for 17 seconds. Your defense adds to it.</summary>
	public class PaperDoll : ArmEntity
	{
		protected override int Life => 1020;
		/// <summary>Where it floats, left or right of you.</summary>
		public int side = 1;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(46f * side, -36f), 0.1f);
			Projectile.spriteDirection = p.direction;
			if ((t + (side > 0 ? 0 : 90)) % 180 == 0) Cut(1f);
		}

		public void Cut(float mult) {
			var near = Near(Projectile.Center, 26f);
			if (near.Count == 0 || !Mine) return;
			float extra = 1.2f * Owner.statDefense / Math.Max(1f, Tag.power);
			BlastAt(near[0].Center, Star(1) ? 7f : 4.5f, (1.1f + extra) * mult, 2f);
			for (int i = -8; i <= 8; i++) Dust.NewDustPerfect(near[0].Center + new Vector2(i * 6f, i * 4f * side), DustID.GoldCoin, Vector2.Zero).noGravity = true;
		}
	}
}
