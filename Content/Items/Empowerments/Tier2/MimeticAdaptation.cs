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
	/// <summary>While wearing the full Mimetic set: Getting hit gives +1% damage for every 10 damage taken (up to +20%) for 8s</summary>
	public class MimeticAdaptation : Empowerment
	{
		public override int Cost => 2;

		int bonus, timer;

		public override void OnHurt(Player player, Player.HurtInfo info) {
			if (!player.GetModPlayer<ArmorSetPlayer>().mimeticSet) return;
			bonus = System.Math.Min(20, bonus + info.Damage / 10);
			timer = 480;
		}

		public override void PostUpdate(Player player) {
			if (timer > 0 && --timer == 0) bonus = 0;
		}

		public override void UpdateEmpowered(Player player) => player.GetDamage(DamageClass.Generic) += 0.01f * bonus;
	}
}
