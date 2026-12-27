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
	/// <summary>Everwinter Crown's skill: a crown of pale light that strikes twice every 2 seconds for 16 seconds.</summary>
	public class PaleCrown : ArmEntity
	{
		protected override int Life => 960;
		/// <summary>After the burst, starlit reactions are stronger still.</summary>
		public bool blessed;
		public void Renew() => Projectile.timeLeft = Life;

		protected override void Step(Player p, int t) {
			Follow(p, 0f, -66f, 0.2f);
			if (t % 120 is not (0 or 12)) return;
			var near = Near(p.Center, 32f);
			if (near.Count > 0) BlastAt(near[t % 120 == 0 || near.Count == 1 ? 0 : 1].Center, 4.5f, 0.6f, 2f);
		}

		public override void Support(Player p, ElementPlayer e) => e.starBoost += 0.1f + (blessed ? 0.3f : 0f) + (Star(2) ? 0.25f : 0f);
	}
}
