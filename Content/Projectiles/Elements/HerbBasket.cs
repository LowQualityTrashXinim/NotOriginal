using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Herb-Picker's Pike: a basket that throws roots. At enemies they burst, at you they are lunch.</summary>
	public class HerbBasket : Familiar
	{
		protected override int Life => 600;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;

		/// <summary>Set by the burst: it follows you and throws faster.</summary>
		public bool busy;

		protected override void Tick(Player p, int t) {
			if (busy) Follow(p, 30f, -40f);
			if (t % (busy ? 40 : 80) != 0) return;
			var near = Near(Projectile.Center, 26f);
			if (near.Count > 0) BlastAt(near[0].Center, 3.5f, 0.55f, 2f);
			if (p.Distance(Projectile.Center) < 480f) Holder.Heal(p.statLifeMax2 * (p.statLife < p.statLifeMax2 * 0.7f ? 0.025f : 0.012f));
		}
	}
}
