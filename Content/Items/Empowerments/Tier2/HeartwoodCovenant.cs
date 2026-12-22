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
	/// <summary>While wearing the full Heartwood set: Killing an enemy heals you 2% of your max life</summary>
	public class HeartwoodCovenant : Empowerment
	{
		public override int Cost => 2;

		public override void OnKill(Player player, NPC target) {
			if (player.GetModPlayer<ArmorSetPlayer>().heartwoodSet) player.Heal(System.Math.Max(1, player.statLifeMax2 / 50));
		}
	}
}
