using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Thousand-Year Puzzle: a solid that turns inside out. Wind grows near it.</summary>
	public class WindPolygon : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 120;
		protected override float Tiles => 8f;
		protected override float Mult => 0.4f;
		protected override float See => 9f;

		protected override void Act(Player p, NPC n) {
			Blast(Tiles, Mult, 1f);
			foreach (NPC o in Near(Projectile.Center, Tiles)) Weaken(o, Element.Wind, 180);
		}

		public override void Support(Player p, ElementPlayer e) {
			e.element[(int)Element.Wind] += 0.2f;
		}
	}
}
