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

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>Your hits on bosses deal +15% damage Bosses deal 10% less damage to you</summary>
	public class Kingslayer : Empowerment
	{
		public override int Cost => 3;

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (target.boss || target.realLife >= 0 && Main.npc[target.realLife].boss) modifiers.FinalDamage *= 1.15f;
		}

		public override void ModifyHurt(Player player, ref Player.HurtModifiers modifiers) {
			int i = modifiers.DamageSource.SourceNPCIndex;
			bool boss = i >= 0 && Main.npc[i].boss;
			if (!boss && modifiers.DamageSource.SourceProjectileLocalIndex >= 0) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.boss) {
						boss = true;
						break;
					}
				}
			}
			if (boss) modifiers.FinalDamage *= 0.9f;
		}
	}
}
