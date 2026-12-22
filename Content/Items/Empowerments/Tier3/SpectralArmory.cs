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
	/// <summary>Every 2s, a spectral blade flies at the enemy nearest you, dealing 60% of your held weapon's damage</summary>
	public class SpectralArmory : Empowerment
	{
		public override int Cost => 3;

		int timer;

		public override void PostUpdate(Player player) {
			if (player.whoAmI != Main.myPlayer || ++timer < 120) return;
			int damage = HeldDamage(player);
			List<NPC> near = Near(player.Center, 40f);
			if (damage <= 0 || near.Count == 0) return;
			timer = 0;
			Projectile p = Bolt(player, player.Center + new Vector2(0f, -40f), near[0].Center, System.Math.Max(1, damage * 3 / 5), W5Style.Steel, 1, 13f);
			p.DamageType = player.HeldItem.DamageType;
		}
	}
}
