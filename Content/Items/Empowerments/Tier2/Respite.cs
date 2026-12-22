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
	/// <summary>After 6s without getting hit, you heal 2% of your max life every second</summary>
	public class Respite : Empowerment
	{
		public override int Cost => 2;

		int calm;

		public override void OnHurt(Player player, Player.HurtInfo info) => calm = 0;

		public override void PostUpdate(Player player) {
			if (++calm >= 360 && calm % 60 == 0 && player.statLife < player.statLifeMax2) player.Heal(System.Math.Max(1, player.statLifeMax2 / 50));
		}
	}
}
