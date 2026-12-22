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
	/// <summary>The last enemy that hurt you takes +15% damage from you for 10s</summary>
	public class Grudge : Empowerment
	{
		int target = -1, timer;

		public override void OnHurt(Player player, Player.HurtInfo info) {
			int npc = info.DamageSource.SourceNPCIndex;
			if (npc < 0 && info.DamageSource.SourceProjectileLocalIndex >= 0) {
				// Projectiles don't say who fired them; blame the nearest enemy.
				List<NPC> near = Near(player.Center, 40f);
				npc = near.Count > 0 ? near[0].whoAmI : -1;
			}
			if (npc >= 0) {
				target = npc;
				timer = 600;
			}
		}

		public override void PostUpdate(Player player) {
			if (timer > 0 && --timer == 0) target = -1;
		}

		public override void ModifyHit(Player player, NPC npc, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (npc.whoAmI == target) modifiers.FinalDamage *= 1.15f;
		}
	}
}
