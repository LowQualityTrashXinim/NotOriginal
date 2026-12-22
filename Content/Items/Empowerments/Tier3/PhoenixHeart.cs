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
	/// <summary>Dying instead makes you explode, dealing X damage to enemies within 15 tiles, and you rise again with 30% life (CD: 5 minutes)</summary>
	public class PhoenixHeart : Empowerment
	{
		public override int Cost => 3;

		public override float[] ScaledDamage => new[] { 300f };

		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override bool PreKill(Player player) {
			if (cooldown > 0) return true;
			cooldown = 18000;
			player.statLife = System.Math.Max(1, player.statLifeMax2 * 3 / 10);
			player.SetImmuneTimeForAllTypes(120);
			if (player.whoAmI == Main.myPlayer) Burst(player, player.Center, 15f, Scaled(300f), W5Style.Fire);
			Text(player, Color.OrangeRed, "Reborn");
			return false;
		}
	}
}
