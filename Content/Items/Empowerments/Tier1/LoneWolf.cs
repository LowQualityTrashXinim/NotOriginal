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
	/// <summary>If this is your only active empowerment: +12% damage +8 defense +10% movement speed</summary>
	public class LoneWolf : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (E(player).Active.Count != 1) return;
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.statDefense += 8;
			player.moveSpeed += 0.1f;
		}
	}
}
