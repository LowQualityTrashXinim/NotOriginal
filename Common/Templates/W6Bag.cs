using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Treasure bag base for wave 6 bosses.</summary>
	public abstract class W6Bag : ModItem
	{
		protected abstract int BossType { get; }
		protected abstract int MaterialType { get; }
		protected abstract int[] Weapons { get; }
		protected abstract int ExpertItem { get; }

		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Purple;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(MaterialType, 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, Weapons));
			itemLoot.Add(ItemDropRule.Common(ExpertItem));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
		}
	}
}
