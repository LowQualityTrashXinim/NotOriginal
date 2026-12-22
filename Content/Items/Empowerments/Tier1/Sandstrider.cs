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
	/// <summary>While in the desert: +12% movement speed During a sandstorm: +12% damage</summary>
	public class Sandstrider : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (!player.ZoneDesert && !player.ZoneUndergroundDesert) return;
			player.moveSpeed += 0.12f;
			if (Terraria.GameContent.Events.Sandstorm.Happening) player.GetDamage(DamageClass.Generic) += 0.12f;
		}
	}
}
