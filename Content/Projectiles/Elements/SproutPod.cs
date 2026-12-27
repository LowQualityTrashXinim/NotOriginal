using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Trainee Ranger's Bow: a seed pod that jumps about and bursts, again and again.</summary>
	public class SproutPod : Familiar
	{
		protected override int Life => 600;
		protected override Way Way => Way.Chase;
		protected override int Every => 48;
		protected override float Tiles => 4f;
		protected override float Mult => 0.5f;
		protected override float See => 8f;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);
	}
}
