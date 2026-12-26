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
	/// <summary>Encore of Tears' other skill: a singer who heals you every 2 seconds for 25 seconds.</summary>
	public class StageSinger : ArmEntity
	{
		protected override int Life => 1500;

		protected override void Step(Player p, int t) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(0f, -72f), 0.12f);
			if (t % 120 == 0) p.GetModPlayer<ElementPlayer>().Heal(p.statLifeMax2 * 0.025f);
		}
	}
}
