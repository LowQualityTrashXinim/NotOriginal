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
	/// <summary>The weapon in your first hotbar slot: +20% damage +10% critical strike chance</summary>
	public class ChosenBlade : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			if (player.selectedItem == 0 && player.HeldItem.damage > 0) player.GetCritChance(player.HeldItem.DamageType) += 10;
		}

		public override void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) {
			if (item == player.inventory[0]) damage += 0.2f;
		}
	}
}
