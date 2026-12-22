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
	/// <summary>Whips: +15% range +10% attack speed</summary>
	public class Lashmaster : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			player.whipRangeMultiplier += 0.15f;
			player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.1f;
		}
	}
}
