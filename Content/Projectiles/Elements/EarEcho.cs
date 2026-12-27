using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Night Harvest: a mask that hums. Everything around it listens, and hurts.</summary>
	public class EarEcho : Familiar
	{
		protected override int Life => 540;
		protected override Way Way => Way.Stay;
		protected override int Every => 80;
		protected override float Tiles => 8f;
		protected override float Mult => 0.8f;
		protected override float See => 9f;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);
	}
}
