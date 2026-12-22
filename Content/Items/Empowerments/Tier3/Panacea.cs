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

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Potion Sickness lasts 40% shorter Drinking a healing potion also removes your debuffs</summary>
	public class Panacea : Empowerment
	{
		public override int Cost => 3;

		int lastDelay;

		public override void PostUpdate(Player player) {
			if (player.potionDelay > lastDelay + 60) {
				player.potionDelay = (int)(player.potionDelay * 0.6f);
				int sick = player.FindBuffIndex(BuffID.PotionSickness);
				if (sick >= 0) player.buffTime[sick] = player.potionDelay;
				for (int i = 0; i < Player.MaxBuffs; i++) {
					int t = player.buffType[i];
					if (t > 0 && Main.debuff[t] && t != BuffID.PotionSickness && !BuffID.Sets.NurseCannotRemoveDebuff[t]) {
						player.DelBuff(i);
						i--;
					}
				}
			}
			lastDelay = player.potionDelay;
		}
	}
}
