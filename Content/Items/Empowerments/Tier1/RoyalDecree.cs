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
	/// <summary>Enemies killed by hurled royal khopeshes (Khopesh of Kings) drop 50% more coins and a heart</summary>
	public class RoyalDecree : Empowerment
	{
		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (target.life > 0 || !Is<M.RoyalKhopesh>(proj)) return;
			int value = (int)(target.value * 0.5f);
			int[] coin = { ItemID.PlatinumCoin, ItemID.GoldCoin, ItemID.SilverCoin, ItemID.CopperCoin };
			int[] worth = { 1000000, 10000, 100, 1 };
			for (int i = 0; i < 4; i++) {
				int n = value / worth[i];
				value %= worth[i];
				if (n > 0) Item.NewItem(target.GetSource_Loot(), target.Hitbox, coin[i], n);
			}
			Item.NewItem(target.GetSource_Loot(), target.Hitbox, ItemID.Heart);
		}
	}
}
