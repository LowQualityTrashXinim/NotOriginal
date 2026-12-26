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
	/// <summary>Violet Decree's skill: marks a spot for 5 seconds. Right-click again to blink to it.</summary>
	public class StarMark : ArmEntity
	{
		protected override int Life => 300;

		protected override void Step(Player p, int t) {
			Projectile.rotation = (float)Math.Sin(t * 0.1f) * 0.15f;
			if (Main.rand.NextBool(2)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(14f, 20f), DustID.WitherLightning, Vector2.Zero, 0, default, 0.6f).noGravity = true;
		}
	}
}
