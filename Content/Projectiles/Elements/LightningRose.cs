using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Overdue Notice: a lamp with a rose of lightning in it.</summary>
	public class LightningRose : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Stay;
		protected override int Every => 30;
		protected override float Tiles => 2.5f;
		protected override float Mult => 0.38f;
		protected override float See => 14f;

		protected override void Act(Player p, NPC n) {
			if (Mine) Arms.Beam(Projectile, Projectile.Center, n.Center, Mult);
			Weaken(n, Element.Lightning, 120);
		}
	}
}
