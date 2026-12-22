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
	/// <summary>While in space: +10% critical strike chance +15% movement speed</summary>
	public class Skyborn : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (!player.ZoneSkyHeight) return;
			player.GetCritChance(DamageClass.Generic) += 10;
			player.moveSpeed += 0.15f;
		}
	}
}
