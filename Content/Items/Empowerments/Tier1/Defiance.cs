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
	/// <summary>+4% damage for each debuff on you (up to +20%)</summary>
	public class Defiance : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			int count = 0;
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int t = player.buffType[i];
				if (t > 0 && Main.debuff[t] && !BuffID.Sets.NurseCannotRemoveDebuff[t]) count++;
			}
			player.GetDamage(DamageClass.Generic) += 0.04f * System.Math.Min(5, count);
		}
	}
}
