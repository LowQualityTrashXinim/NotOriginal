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
	/// <summary>Moonhorn Hymnal's skill: holy ground that walks with you for 15 seconds and opens enemies to Grass.</summary>
	public class MoonGlade : ArmEntity
	{
		public const float Radius = 9f;
		protected override int Life => 900;
		int rest, songs;

		protected override void Step(Player p, int t) {
			if (t == 1) songs = Star(6) ? 8 : 0;
			if (rest > 0) rest--;
			Projectile.Center = p.Center;
			Projectile.rotation += 0.01f;
			Edge(Radius, 2);
			if (t % 110 != 0) return;
			var near = Near(p.Center, Radius);
			if (near.Count == 0) return;
			Blast(Radius, 0.5f, 0f);
			foreach (NPC n in near) Weaken(n, Element.Grass, 300);
			if (songs > 0) {
				songs--;
				BlastAt(near[0].Center, 4f, 0.8f, 0f, false);
				if (Holder.hymn > 0) Holder.hymn += 2;
			}
			if (!Star(4) || rest > 0) return;
			rest = 300;
			p.statMana = Math.Min(p.statManaMax2, p.statMana + 15);
		}
	}
}
