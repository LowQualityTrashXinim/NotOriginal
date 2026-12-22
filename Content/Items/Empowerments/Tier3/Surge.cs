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
	/// <summary>While overempowered: +15% damage +10% attack speed +10 defense</summary>
	public class Surge : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			if (!player.HasBuff(ModContent.BuffType<Overempowered>())) return;
			player.GetDamage(DamageClass.Generic) += 0.15f;
			player.GetAttackSpeed(DamageClass.Generic) += 0.1f;
			player.statDefense += 10;
		}
	}
}
