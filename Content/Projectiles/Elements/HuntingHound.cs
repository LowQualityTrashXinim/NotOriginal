using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Trapper's Pike: a hound of sparks. Its bites give you a little life.</summary>
	public class HuntingHound : Familiar
	{
		protected override int Life => 840;
		protected override Way Way => Way.Chase;
		protected override int Every => 100;
		protected override float Tiles => 3.5f;
		protected override float Mult => 0.8f;

		protected override void Act(Player p, NPC n) {
			if (Projectile.Distance(n.Center) > 160f) return;
			BlastAt(n.Center, Tiles, Mult, 3f);
			Holder.Heal(p.statLifeMax2 * 0.015f);
		}
	}
}
