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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>During the spell card cooldown, +1% damage for every 2s left (up to +20%)</summary>
	public class Impatience : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			int i = player.FindBuffIndex(ModContent.BuffType<SpellCooldown>());
			if (i >= 0) player.GetDamage(DamageClass.Generic) += 0.01f * System.Math.Min(20, player.buffTime[i] / 120);
		}
	}
}
