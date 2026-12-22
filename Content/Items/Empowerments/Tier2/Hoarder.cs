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
	/// <summary>For each different Empowerment you carry, active or not (up to 10): +1% damage +1 defense</summary>
	public class Hoarder : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			HashSet<int> kinds = new HashSet<int>();
			for (int i = 0; i < 58; i++) {
				if (player.inventory[i].ModItem is Empowerment) kinds.Add(player.inventory[i].type);
			}
			int n = System.Math.Min(10, kinds.Count);
			player.GetDamage(DamageClass.Generic) += 0.01f * n;
			player.statDefense += n;
		}
	}
}
