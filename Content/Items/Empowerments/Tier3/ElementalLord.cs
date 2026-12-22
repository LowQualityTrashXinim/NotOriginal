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
	/// <summary>Your hits take turns inflicting On Fire!, Frostburn and Poisoned for 4s Enemies with all three take +20% damage from you</summary>
	public class ElementalLord : Empowerment
	{
		public override int Cost => 3;

		int turn;

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (target.HasBuff(BuffID.OnFire) && target.HasBuff(BuffID.Frostburn) && target.HasBuff(BuffID.Poisoned)) modifiers.FinalDamage *= 1.2f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			int[] debuffs = { BuffID.OnFire, BuffID.Frostburn, BuffID.Poisoned };
			target.AddBuff(debuffs[turn++ % 3], 240);
		}
	}
}
