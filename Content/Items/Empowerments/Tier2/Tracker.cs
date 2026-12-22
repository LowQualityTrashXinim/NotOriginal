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

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>Your hits on enemies moving away from you deal +15% damage and slow them down</summary>
	public class Tracker : Empowerment
	{
		public override int Cost => 2;

		static bool Fleeing(Player player, NPC n) => n.velocity.LengthSquared() > 1f && Vector2.Dot(n.velocity, n.Center - player.Center) > 0f;

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (Fleeing(player, target)) modifiers.FinalDamage *= 1.15f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Fleeing(player, target) && !target.boss) target.AddBuff(BuffID.Slow, 120);
		}
	}
}
