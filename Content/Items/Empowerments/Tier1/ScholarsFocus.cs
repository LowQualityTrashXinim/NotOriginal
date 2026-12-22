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
	/// <summary>Magic: Above half mana: +10% magic damage Below half mana: magic weapons cost 15% less mana</summary>
	public class ScholarsFocus : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (player.statMana > player.statManaMax2 / 2) player.GetDamage(DamageClass.Magic) += 0.1f;
			else player.manaCost -= 0.15f;
		}
	}
}
