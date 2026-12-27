using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Field Marshal's Bow: a standard to hold your ground at.</summary>
	public class WarStandard : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;

		protected override void Tick(Player p, int t) {
			Edge(11f, 2);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Inside(p, 11f)) return;
			p.statDefense += 14;
			e.element[(int)Element.Stone] += 0.15f;
			p.noKnockback = true;
		}
	}
}
