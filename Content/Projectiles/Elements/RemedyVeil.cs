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
	/// <summary>White Viper Pharmacopeia's burst: for 14 seconds, a new shield, a little life and a burst of vines every 2.5 seconds.</summary>
	public class RemedyVeil : ArmEntity
	{
		protected override int Life => 840;

		protected override void Step(Player p, int t) {
			Projectile.Center = p.Center - new Vector2(0f, 54f);
			if (t % 150 != 1) return;
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			e.Shield(10 + p.statLifeMax2 * 8 / 100, 160);
			e.Heal(p.statLifeMax2 * 0.02f);
			if (t > 1) BlastAt(p.Center, 7f, Star(6) ? 1.5f : 0.9f, 3f);
		}
	}
}
