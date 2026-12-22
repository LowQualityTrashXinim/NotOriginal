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
	/// <summary>For each combo accessory you wear: +3% damage +2 defense</summary>
	public class Fusionist : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			int n = 0;
			for (int i = 3; i < 10; i++) {
				if (player.armor[i].ModItem is Common.Templates.ComboAccessory) n++;
			}
			player.GetDamage(DamageClass.Generic) += 0.03f * n;
			player.statDefense += 2 * n;
		}
	}
}
