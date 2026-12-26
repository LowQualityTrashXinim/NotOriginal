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
	/// <summary>Moonjelly Grimoire's skill: drifts in place for 12 seconds, stinging enemies and healing you when you are near.</summary>
	public class MoonJelly : ArmEntity
	{
		protected override int Life => 720;
		/// <summary>The burst makes it last again.</summary>
		public void Renew() => Projectile.timeLeft = Life;

		protected override void Step(Player p, int t) {
			if (t % 110 != 0) return;
			Blast(7f, 0.9f, 1f);
			Edge(7f, 30);
			if (Inside(p, 13f)) p.GetModPlayer<ElementPlayer>().Heal((2f + p.statLifeMax2 * 0.012f) * (Star(2) && p.statLife < p.statLifeMax2 / 2 ? 1.6f : 1f));
		}
	}
}
