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
	/// <summary>Changes with the moon: Full moon: +10% damage New moon: +10 defense Any other phase: +6% critical strike chance</summary>
	public class LunarCalendar : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (Main.moonPhase == 0) player.GetDamage(DamageClass.Generic) += 0.1f;
			else if (Main.moonPhase == 4) player.statDefense += 10;
			else player.GetCritChance(DamageClass.Generic) += 6;
		}
	}
}
