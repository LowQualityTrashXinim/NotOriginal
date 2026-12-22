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
	/// <summary>While you wear a line attunement: +8% damage +4 defense</summary>
	public class ResoundingCore : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) {
			for (int i = 3; i < 10; i++) {
				if (player.armor[i].ModItem is Common.Templates.AttunementItem) {
					player.GetDamage(DamageClass.Generic) += 0.08f;
					player.statDefense += 4;
					return;
				}
			}
		}
	}
}
