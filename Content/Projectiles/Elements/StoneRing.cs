using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Bedrock: a ring of stone. You fight better inside.</summary>
	public class StoneRing : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;
		protected override int Size => 100;

		protected override bool Bob => false;
		public const float Radius = 10f;

		protected override void Tick(Player p, int t) {
			if (t == 1 && Star(6)) Projectile.timeLeft += 300;
			Edge(10f, 2);
			if (t % 120 == 0) Blast(Radius, 0.4f, 1f);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Inside(p, 10f)) return;
			p.GetCritChance(DamageClass.Generic) += 10f;
			if (!Star(1)) return;
			p.GetCritChance(DamageClass.Generic) += 6f;
			p.noKnockback = true;
		}
	}
}
