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
	/// <summary>+2 minion slots Your minions deal +1% damage for each minion slot you are using</summary>
	public class Legion : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			player.maxMinions += 2;
			player.GetDamage(DamageClass.Summon) += 0.01f * (int)player.slotsMinions;
		}
	}
}
