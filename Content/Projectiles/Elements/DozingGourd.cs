using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Drowsing Leaf: a gourd that snores. It looks after you when you are hurt, and hits whoever is near when you are not.</summary>
	public class DozingGourd : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		protected override void Tick(Player p, int t) {
			if (t % 120 != 0) return;
			if (p.statLife < p.statLifeMax2 * 0.7f) {
				Holder.Heal(p.statLifeMax2 * 0.05f);
				return;
			}
			var near = Near(Projectile.Center, 26f);
			if (near.Count > 0) BlastAt(near[0].Center, 4f, 1f, 2f);
		}
	}
}
