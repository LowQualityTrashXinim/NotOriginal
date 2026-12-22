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
	/// <summary>While you wear no armor (helmet, chest or legs): +12% damage +15% movement speed</summary>
	public class Unburdened : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (!player.armor[0].IsAir || !player.armor[1].IsAir || !player.armor[2].IsAir) return;
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.moveSpeed += 0.15f;
		}
	}
}
