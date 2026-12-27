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
	/// <summary>Voidfin Longsword: a tear left by a cold reaction. A charged attack takes it in.</summary>
	public class VoidRift : ArmEntity
	{
		protected override int Life => 900;
		protected override int Size => 30;

		protected override void Step(Player p, int t) {
			Projectile.rotation -= 0.04f;
			if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(26f, 26f), DustID.PurpleTorch, Vector2.Zero, 0, default, 1f).velocity = Main.rand.NextVector2Circular(1f, 1f);
		}
	}
}
