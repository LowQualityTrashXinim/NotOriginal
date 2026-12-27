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
	/// <summary>Newmoon Lullaby's skill: rings on water that follow you for 25 seconds. Moonlit reactions gather in them.</summary>
	public class MoonRipple : ArmEntity
	{
		protected override int Life => 1500;
		protected override int Size => 90;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center + new Vector2(0f, 10f);
			Projectile.scale = 1f + 0.1f * (float)Math.Sin(t * 0.05f);
			if (t % 90 == 0) Blast(8f, 0.4f, 0f);
		}
	}
}
