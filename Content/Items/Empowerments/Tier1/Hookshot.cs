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
	/// <summary>While hanging from a grappling hook: +15% damage +10 defense</summary>
	public class Hookshot : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (player.grapCount <= 0) return;
			player.GetDamage(DamageClass.Generic) += 0.15f;
			player.statDefense += 10;
		}
	}
}
