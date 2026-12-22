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
	/// <summary>While riding a mount: +12% damage +8 defense</summary>
	public class Cavalier : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (!player.mount.Active) return;
			player.GetDamage(DamageClass.Generic) += 0.12f;
			player.statDefense += 8;
		}
	}
}
