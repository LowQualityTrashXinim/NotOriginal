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
	/// <summary>For each other active tier 1 empowerment: +3% damage +2 defense</summary>
	public class Mentor : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			int n = 0;
			foreach (Empowerment e in E(player).Active) {
				if (e.Cost == 1) n++;
			}
			player.GetDamage(DamageClass.Generic) += 0.03f * n;
			player.statDefense += 2 * n;
		}
	}
}
