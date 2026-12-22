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
	/// <summary>While below 50% life: +20% attack speed +10% movement speed</summary>
	public class Adrenaline : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			if (player.statLife >= player.statLifeMax2 / 2) return;
			player.GetAttackSpeed(DamageClass.Generic) += 0.2f;
			player.moveSpeed += 0.1f;
		}
	}
}
