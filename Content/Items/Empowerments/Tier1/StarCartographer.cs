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
	/// <summary>Meridian shards deal +25% damage Meridian star nodes heal you 2 life when they hit (CD: 0.25s)</summary>
	public class StarCartographer : Empowerment
	{
		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (Is<M.MeridianShard>(proj)) modifiers.FinalDamage *= 1.25f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || !Is<M.StarNode>(proj)) return;
			cooldown = 15;
			player.Heal(2);
		}
	}
}
