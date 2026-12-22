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
	/// <summary>Hits with the swing of a melee weapon itself (not its projectiles) deal +20% damage</summary>
	public class BrawlersOath : Empowerment
	{
		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (item != null) modifiers.FinalDamage *= 1.2f;
		}
	}
}
