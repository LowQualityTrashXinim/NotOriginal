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
	/// <summary>While wearing the full Ember Bronze set: Hitting the same enemy 6 times within 2s smelts it: that hit deals x2 damage</summary>
	public class EmberBronzeSmelt : Empowerment
	{
		public override int Cost => 2;

		int target = -1, count;
		uint last;

		public override void ModifyHit(Player player, NPC npc, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (!player.GetModPlayer<ArmorSetPlayer>().emberBronzeSet || Proc(proj)) return;
			count = npc.whoAmI == target && Main.GameUpdateCount - last <= 120 ? count + 1 : 1;
			target = npc.whoAmI;
			last = Main.GameUpdateCount;
			if (count >= 6) {
				count = 0;
				modifiers.FinalDamage *= 2f;
				npc.AddBuff(BuffID.OnFire3, 180);
			}
		}
	}
}
