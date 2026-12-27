using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Turnstone Top: a stone top that hops from enemy to enemy.</summary>
	public class DrillTop : Familiar
	{
		protected override int Life => 840;
		protected override Way Way => Way.Chase;
		protected override int Every => 0;

		/// <summary>After the burst it hops faster.</summary>
		public bool wild;

		protected override void Tick(Player p, int t) {
			Projectile.rotation = 0.2f * (float)Math.Sin(t * 0.4f);
			if (t % (wild ? 55 : 90) != 0) return;
			var near = Near(Projectile.Center, 10f);
			if (near.Count > 0) Blast(4.5f, 0.75f, 5f);
		}
	}
}
