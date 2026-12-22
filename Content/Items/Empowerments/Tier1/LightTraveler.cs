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
	/// <summary>For each empty inventory slot (up to 15): +1% damage +1% movement speed</summary>
	public class LightTraveler : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			int empty = 0;
			for (int i = 0; i < 50; i++) {
				if (player.inventory[i].IsAir) empty++;
			}
			empty = System.Math.Min(15, empty);
			player.GetDamage(DamageClass.Generic) += 0.01f * empty;
			player.moveSpeed += 0.01f * empty;
		}
	}
}
