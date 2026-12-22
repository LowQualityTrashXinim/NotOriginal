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
	/// <summary>Each hit gives +1% damage (up to +20%) Getting hit resets it</summary>
	public class UnbrokenStreak : Empowerment
	{
		int streak;

		public override void UpdateEmpowered(Player player) => player.GetDamage(DamageClass.Generic) += 0.01f * streak;

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (!Proc(proj) && streak < 20) streak++;
		}

		public override void OnHurt(Player player, Player.HurtInfo info) => streak = 0;
	}
}
