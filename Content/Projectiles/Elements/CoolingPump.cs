using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Tinkerer's Spanner: a pump that throws balls of water. Quicker under moonlight.</summary>
	public class CoolingPump : Familiar
	{
		protected override int Life => 840;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;

		protected override void Tick(Player p, int t) {
			if (t % (Holder.moon > 0 ? 60 : 90) != 0) return;
			var near = Near(Projectile.Center, 30f);
			if (near.Count > 0) BlastAt(near[0].Center, 4f, 0.55f, 2f);
		}
	}
}
