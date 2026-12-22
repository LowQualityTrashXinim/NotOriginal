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
	/// <summary>Mossmaul waves and thorns launch non-boss enemies into the air They deal +20% damage to enemies standing on the ground</summary>
	public class Groundbreaker : Empowerment
	{
		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if ((Is<M.MossWave>(proj) || Is<M.MossSpike>(proj)) && target.velocity.Y == 0f && !target.noGravity) modifiers.FinalDamage *= 1.2f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if ((Is<M.MossWave>(proj) || Is<M.MossSpike>(proj)) && !target.boss && target.knockBackResist > 0f) target.velocity.Y = -8f * target.knockBackResist - 2f;
		}
	}
}
