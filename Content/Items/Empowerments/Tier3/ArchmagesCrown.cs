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
	/// <summary>Magic weapons cost 25% less mana Mana regenerates much faster +8% magic critical strike chance</summary>
	public class ArchmagesCrown : Empowerment
	{
		public override int Cost => 3;

		public override void UpdateEmpowered(Player player) {
			player.manaCost -= 0.25f;
			player.manaRegenBonus += 40;
			player.GetCritChance(DamageClass.Magic) += 8;
		}
	}
}
