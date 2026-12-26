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
	/// <summary>Raincourt Blade's burst: 18 seconds of falling water blades. Your normal attacks grow inside.</summary>
	public class RainGarden : ArmEntity
	{
		public const float Radius = 13f;
		protected override int Life => 1080;

		protected override void Step(Player p, int t) {
			Edge(Radius, 3);
			for (int i = 0; i < 2; i++) Dust.NewDustPerfect(Projectile.Center + new Vector2(Main.rand.NextFloat(-Radius, Radius) * 16f, -150f), DustID.DungeonWater, new Vector2(0f, 9f), 60, default, 1.1f).noGravity = true;
			if (t % 28 != 0 || !Mine) return;
			var near = Near(Projectile.Center, Radius);
			Vector2 at = near.Count > 0 ? Main.rand.Next(near).Center : Projectile.Center + Main.rand.NextVector2Circular(Radius, Radius * 0.5f) * 16f;
			Arms.Beam(Projectile, at - new Vector2(0f, 260f), at, 0.6f, t % 84 == 0);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (Inside(p, Radius)) e.attack[(int)Attack.Normal] += 0.2f;
		}
	}
}
