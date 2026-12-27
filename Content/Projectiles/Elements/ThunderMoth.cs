using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Nightfeather Bow: a large moth with sparks on its wings.</summary>
	public class ThunderMoth : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 60;
		protected override float Tiles => 2f;
		protected override float Mult => 0.6f;

		protected override void Act(Player p, NPC n) {
			if (Mine) Arms.Beam(Projectile, Projectile.Center, n.Center, Mult);
		}
	}
}
