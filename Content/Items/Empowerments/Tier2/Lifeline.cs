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
	/// <summary>Getting hit below 25% life heals you 25% of your max life (CD: 90s)</summary>
	public class Lifeline : Empowerment
	{
		public override int Cost => 2;

		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void OnHurt(Player player, Player.HurtInfo info) {
			if (cooldown > 0 || player.statLife <= 0 || player.statLife >= player.statLifeMax2 / 4) return;
			cooldown = 5400;
			player.Heal(player.statLifeMax2 / 4);
		}
	}
}
