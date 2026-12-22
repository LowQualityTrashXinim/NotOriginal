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
	/// <summary>While holding the Clawpick: +50% mining speed Clawpick boulders shatter into 4 pebbles when they hit, each dealing X damage</summary>
	public class QuarrymansOath : Empowerment
	{
		public override float[] ScaledDamage => new[] { 20f };

		public override void UpdateEmpowered(Player player) {
			if (Holding<M.Clawpick>(player)) player.pickSpeed -= 0.33f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (!Is<M.ClawBoulder>(proj)) return;
			for (int i = 0; i < 4; i++) {
				Bolt(player, target.Center, target.Center + new Vector2(-1.5f + i, -2f) * 40f, Scaled(20f), W5Style.Sand, 2, 8f);
			}
		}
	}
}
