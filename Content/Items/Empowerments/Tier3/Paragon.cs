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
	/// <summary>For each point of power you have (active or not): +2% damage +1 defense</summary>
	public class Paragon : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			int p = E(player).Capacity;
			player.GetDamage(DamageClass.Generic) += 0.02f * p;
			player.statDefense += p;
		}
	}
}
