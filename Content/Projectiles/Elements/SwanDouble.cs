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
	/// <summary>Swan-Ice Foil's skill: a double of ice that dances beside you for 15 seconds.</summary>
	public class SwanDouble : ArmEntity
	{
		protected override int Life => 900;

		protected override void Step(Player p, int t) {
			var near = Near(p.Center, 28f);
			Vector2 to = near.Count > 0 ? near[0].Center + new Vector2(near[0].Center.X > p.Center.X ? -50f : 50f, -10f) : p.Center + new Vector2(-p.direction * 46f, -6f);
			Projectile.Center = Vector2.Lerp(Projectile.Center, to, 0.09f);
			Projectile.spriteDirection = t / 24 % 2 == 0 ? 1 : -1;
			if (t % 90 != 0) return;
			Blast(5f, 0.6f, 1f);
			if (Star(2)) foreach (NPC n in Near(Projectile.Center, 8f)) Weaken(n, Element.Ice, 180);
		}

		public override void Support(Player p, ElementPlayer e) => e.starBoost += Star(6) ? 0.45f : 0.2f;
	}
}
