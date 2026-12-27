using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Witch-Hunter's Bell: a bell that follows you and tolls for everyone near.</summary>
	public class TollingBell : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 108;
		protected override float Tiles => 7f;
		protected override float Mult => 0.7f;
		protected override float See => 8f;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);
	}
}
