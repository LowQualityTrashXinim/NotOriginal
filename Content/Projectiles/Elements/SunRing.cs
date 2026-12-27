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
	/// <summary>Noonfall Greatsword's skill: a ring of fire around you for 12 seconds.</summary>
	public class SunRing : ArmEntity
	{
		protected override int Life => 720;
		protected override int Size => 96;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center;
			Projectile.rotation += 0.06f;
			if (t % 60 != 0) return;
			Blast(8f, 0.45f, 1f);
			var near = Near(p.Center, 8f);
			if (Star(2)) foreach (NPC n in near) ElementNPC.Of(n).brittle = Math.Max(ElementNPC.Of(n).brittle, 90);
			if (Star(6) && t % 180 == 0 && near.Count > 0) BlastAt(Main.rand.Next(near).Center, 5f, 2f, 7f);
		}
	}
}
