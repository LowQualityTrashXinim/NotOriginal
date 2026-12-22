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
	/// <summary>For 30s after you respawn: +20% damage +10 defense</summary>
	public class SecondBreath : Empowerment
	{
		int timer;

		public override void OnRespawn(Player player) => timer = 1800;

		public override void UpdateEmpowered(Player player) {
			if (timer <= 0) return;
			player.GetDamage(DamageClass.Generic) += 0.2f;
			player.statDefense += 10;
		}

		public override void PostUpdate(Player player) {
			if (timer > 0) timer--;
		}
	}
}
