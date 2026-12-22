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
	/// <summary>+1% damage for each platinum coin you carry (up to +10%)</summary>
	public class GildedPurse : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			int platinum = 0;
			for (int i = 0; i < 58; i++) {
				if (player.inventory[i].type == ItemID.PlatinumCoin) platinum += player.inventory[i].stack;
			}
			player.GetDamage(DamageClass.Generic) += 0.01f * System.Math.Min(10, platinum);
		}
	}
}
