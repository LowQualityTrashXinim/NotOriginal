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
	/// <summary>While in the snow: +8 defense Immune to Chilled, Frozen and Frostburn</summary>
	public class Frostborn : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (!player.ZoneSnow) return;
			player.statDefense += 8;
			player.buffImmune[BuffID.Chilled] = player.buffImmune[BuffID.Frozen] = player.buffImmune[BuffID.Frostburn] = player.buffImmune[BuffID.Frostburn2] = true;
		}
	}
}
