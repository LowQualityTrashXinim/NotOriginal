using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Chalkbloom's skill: for 30 seconds, hits on enemies within 11 tiles make a stone flower burst, once every 1.5 seconds.</summary>
	public class ChalkFlower : ArmEntity
	{
		public const float Radius = 11f;
		protected override int Life => 1800;
		int rest;

		protected override void Step(Player p, int t) {
			if (rest > 0) rest--;
			Edge(Radius, 2);
		}

		/// <summary>Called for every hit of an elemental weapon. defense adds to the damage.</summary>
		public void Bloom(NPC n) {
			if (rest > 0 || n.Distance(Projectile.Center) > Radius * 16f) return;
			rest = 90;
			float extra = 1.5f * Owner.statDefense / Math.Max(1f, Tag.power);
			BlastAt(n.Center, 4f, (1.1f + extra) * (n.life < n.lifeMax / 2 ? 1.25f : 1f), 2f);
		}

		public bool Holds(Vector2 at) => at.Distance(Projectile.Center) < Radius * 16f;
	}
}
