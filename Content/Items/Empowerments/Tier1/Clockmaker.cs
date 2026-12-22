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
	/// <summary>While holding the Escapement: +10% ranged critical strike chance Its ricochet rounds deal x1.5 damage</summary>
	public class Clockmaker : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			if (Holding<R.Escapement>(player)) player.GetCritChance(DamageClass.Ranged) += 10;
		}

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (Is<R.EscapementRound>(proj)) modifiers.FinalDamage *= 1.5f;
		}
	}
}
