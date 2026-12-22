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
	/// <summary>+1% damage for each buff on you (up to +12%) Debuffs don't count</summary>
	public class PotionSommelier : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			int count = 0;
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int t = player.buffType[i];
				if (t > 0 && !Main.debuff[t] && player.buffTime[i] > 2) count++;
			}
			player.GetDamage(DamageClass.Generic) += 0.01f * System.Math.Min(12, count);
		}
	}
}
