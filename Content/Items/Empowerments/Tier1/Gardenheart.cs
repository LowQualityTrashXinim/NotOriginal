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
	/// <summary>Petalstorm vortex hits heal you 1 life (CD: 0.2s)</summary>
	public class Gardenheart : Empowerment
	{
		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || !Is<M.PetalVortex>(proj)) return;
			cooldown = 12;
			player.Heal(1);
		}
	}
}
