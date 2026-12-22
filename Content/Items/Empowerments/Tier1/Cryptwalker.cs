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

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>While in the Dungeon: +6 defense Killing an enemy heals you 5 life</summary>
	public class Cryptwalker : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (player.ZoneDungeon) player.statDefense += 6;
		}

		public override void OnKill(Player player, NPC target) {
			if (player.ZoneDungeon) player.Heal(5);
		}
	}
}
