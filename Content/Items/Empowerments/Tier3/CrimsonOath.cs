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
	/// <summary>+20% damage +10% critical strike chance Healing potions don't heal you</summary>
	public class CrimsonOath : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			player.GetDamage(DamageClass.Generic) += 0.2f;
			player.GetCritChance(DamageClass.Generic) += 10;
		}

		public override void ModifyHealLife(Player player, Item item, ref int healValue) => healValue = 0;
	}
}
