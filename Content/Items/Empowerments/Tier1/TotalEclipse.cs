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
	/// <summary>Umbra Edge eclipse bursts deal +30% damage and confuse non-boss enemies for 3s</summary>
	public class TotalEclipse : Empowerment
	{
		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (Is<M.EclipseBurst>(proj)) modifiers.FinalDamage *= 1.3f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Is<M.EclipseBurst>(proj) && !target.boss) target.AddBuff(BuffID.Confused, 180);
		}
	}
}
