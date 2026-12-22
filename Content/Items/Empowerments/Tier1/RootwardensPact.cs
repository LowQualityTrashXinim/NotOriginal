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
	/// <summary>Barkbow arrows root non-boss enemies for 0.5s Rooted enemies take +20% damage from the Barkbow</summary>
	public class RootwardensPact : Empowerment
	{
		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (From<R.Barkbow>(item, proj) && Status(target).root > 0) modifiers.FinalDamage *= 1.2f;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (From<R.Barkbow>(item, proj) && !target.boss) Status(target).root = System.Math.Max(Status(target).root, 30);
		}
	}
}
