using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Vanishing Act: a box nobody should look into. It shoots what it finds on enemies.</summary>
	public class CuriousBox : Familiar
	{
		protected override int Life => 600;
		protected override Way Way => Way.Stay;
		protected override int Every => 60;
		protected override float Tiles => 3f;
		protected override float Mult => 0.5f;

		protected override void Act(Player p, NPC n) {
			BlastAt(n.Center, Tiles, Mult, 1f);
			Element e = Absorb(20f);
			if (Mine && e is Element.Fire or Element.Water or Element.Ice or Element.Lightning) Arms.Blast(p, n.Center, Tiles, Tag.power, Tag.arm, 0.4f, e, Attack.Burst, 1f);
		}
	}
}
