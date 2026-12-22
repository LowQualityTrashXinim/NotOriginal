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
	/// <summary>Riposte counter-slashes heal you 3% of your max life (CD: 1s)</summary>
	public class DuelistsCode : Empowerment
	{
		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || !Is<M.RiposteSlash>(proj)) return;
			cooldown = 60;
			player.Heal(System.Math.Max(1, player.statLifeMax2 * 3 / 100));
		}
	}
}
