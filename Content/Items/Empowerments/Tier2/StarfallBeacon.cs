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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>While wearing the full Starfall set: Every 6s, a star falls on the enemy nearest your cursor, dealing X damage</summary>
	public class StarfallBeacon : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 50f };

		int timer;

		public override void PostUpdate(Player player) {
			if (!player.GetModPlayer<ArmorSetPlayer>().starfallSet || player.whoAmI != Main.myPlayer || ++timer < 360) return;
			List<NPC> near = Near(Main.MouseWorld, 30f);
			if (near.Count == 0) return;
			timer = 0;
			Bolt(player, near[0].Center + new Vector2(Main.rand.NextFloat(-100f, 100f), -600f), near[0].Center, Scaled(50f), W5Style.Star, 3, 14f);
		}
	}
}
