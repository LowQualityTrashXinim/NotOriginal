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
	/// <summary>+60 maximum life +1% damage for every 20 maximum life above 400</summary>
	public class TitansHeart : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			player.statLifeMax2 += 60;
			if (player.statLifeMax2 > 400) player.GetDamage(DamageClass.Generic) += 0.01f * ((player.statLifeMax2 - 400) / 20);
		}
	}
}
