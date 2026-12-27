using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Hundred Trades: a ring of grass and sparks that costs you some life, and gives back more.</summary>
	public class MendingRing : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Self;
		protected override int Every => 90;
		protected override float Tiles => 6f;
		protected override float Mult => 0.4f;
		protected override float See => 7f;
		protected override int Size => 70;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);

		protected override void Tick(Player p, int t) {
			if (t % 90 == 0) Holder.Heal(p.statLifeMax2 * 0.025f);
		}
	}
}
