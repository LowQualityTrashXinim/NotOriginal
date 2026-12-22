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
	/// <summary>Gearsaw cog shrapnel inflicts Broken Armor for 5s Gearsaw hits on enemies with Broken Armor deal +10% damage</summary>
	public class Cogwright : Empowerment
	{
		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (From<M.Gearsaw>(item, proj) && target.HasBuff(BuffID.BrokenArmor)) modifiers.FinalDamage *= 1.1f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Is<CogShrapnel>(proj)) target.AddBuff(BuffID.BrokenArmor, 300);
		}
	}
}
