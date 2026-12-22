using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Every 15th kill calls a shower of 6 stars on the enemies nearest your cursor, each dealing X damage</summary>
	public class Starsoul : Empowerment
	{
		public override int Cost => 3;

		public override float[] ScaledDamage => new[] { 60f };

		int kills;

		public override void OnKill(Player player, NPC target) {
			if (++kills < 15) return;
			kills = 0;
			List<NPC> near = Near(Main.MouseWorld, 35f);
			for (int i = 0; i < 6; i++) {
				Vector2 at = near.Count > 0 ? near[i % near.Count].Center : Main.MouseWorld + new Vector2(Main.rand.NextFloat(-120f, 120f), 0f);
				Bolt(player, at + new Vector2(Main.rand.NextFloat(-150f, 150f), -650f), at, Scaled(60f), W5Style.Star, 3, 12f);
			}
		}
	}
}
