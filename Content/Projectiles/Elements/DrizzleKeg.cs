using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Sourwort Bow: a frozen keg. Close to it you heal, and enemies freeze.</summary>
	public class DrizzleKeg : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Stay;
		protected override int Every => 120;
		protected override float Tiles => 8f;
		protected override float Mult => 0.6f;
		protected override float See => 9f;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);

		protected override void Tick(Player p, int t) {
			Edge(8f, 2);
			if (t % 120 == 0 && Inside(p, 8f)) Holder.Heal(p.statLifeMax2 * 0.03f);
		}
	}
}
