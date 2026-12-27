using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Front-Page Lens: an area under a storm of camera flashes.</summary>
	public class PressFlash : Familiar
	{
		protected override int Life => 300;
		protected override Way Way => Way.Stay;
		protected override int Every => 25;
		protected override float Tiles => 7f;
		protected override float Mult => 0.32f;
		protected override float See => 8f;
		protected override int Size => 56;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);

		protected override void Tick(Player p, int t) {
			Edge(7f, 2);
			if (t % 60 == 0 && Inside(p, 7f)) Holder.Heal(p.statLifeMax2 * 0.02f);
		}
	}
}
