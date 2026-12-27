using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Current: one large bubble that takes its time.</summary>
	public class SlowBubble : Familiar
	{
		protected override int Life => 270;
		protected override Way Way => Way.Self;
		protected override int Every => 0;
		protected override int Size => 70;

		protected override bool Bob => false;

		protected override void Tick(Player p, int t) {
			if (t == 1) {
				last = p.Center;
				aim = Main.MouseWorld.DirectionFrom(p.Center).SafeNormalize(Vector2.UnitX) * (Star(2) ? 1.6f : 2.4f);
				if (Star(2)) Projectile.timeLeft += 180;
			}
			Projectile.Center = last += aim;
			if (t % 30 == 0) Blast(5f, 0.85f, 1f);
		}

		Vector2 last, aim;
	}
}
