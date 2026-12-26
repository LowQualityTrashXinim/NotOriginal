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
	/// <summary>Popcracker Primer's burst: for 8 seconds, crackers go off on the nearest enemies around you.</summary>
	public class PopStorm : ArmEntity
	{
		protected override int Life => 480;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center - new Vector2(0f, 62f);
			if (t % 24 != 0) return;
			var near = Near(p.Center, 28f);
			for (int i = 0; i < Math.Min(3, near.Count); i++) BlastAt(near[i].Center + Main.rand.NextVector2Circular(12f, 12f), 2.5f, 0.6f, 2f, i == 0);
		}
	}
}
