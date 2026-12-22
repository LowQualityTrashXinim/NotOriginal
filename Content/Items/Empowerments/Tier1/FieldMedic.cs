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
	/// <summary>Drinking a healing potion gives you +10 defense for 8s</summary>
	public class FieldMedic : Empowerment
	{
		int lastDelay, guard;

		public override void UpdateEmpowered(Player player) {
			if (guard > 0) player.statDefense += 10;
		}

		public override void PostUpdate(Player player) {
			if (player.potionDelay > lastDelay + 60) guard = 480;
			lastDelay = player.potionDelay;
			if (guard > 0) guard--;
		}
	}
}
