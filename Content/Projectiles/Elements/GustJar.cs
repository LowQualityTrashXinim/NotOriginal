using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Wind-Spirit Reagent: a jar with a small storm in it, and whatever that picks up.</summary>
	public class GustJar : Familiar
	{
		protected override int Life => 480;
		protected override Way Way => Way.Stay;
		protected override int Every => 120;
		protected override float Tiles => 8f;
		protected override float Mult => 1f;
		protected override float See => 11f;

		protected override void Act(Player p, NPC n) {
			ElementalArm.Pull(Projectile.Center, 12f, 9f);
			Blast(Tiles, Mult, 0f);
			Element e = Absorb(10f);
			if (Mine && e is Element.Fire or Element.Water or Element.Ice or Element.Lightning) Arms.Blast(p, Projectile.Center, Tiles, Tag.power, Tag.arm, 0.5f, e, Attack.Burst, 0f);
		}
	}
}
