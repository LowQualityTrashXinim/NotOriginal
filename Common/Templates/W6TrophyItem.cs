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
	/// <summary>Trophy item base for wave 6 bosses.</summary>
	public abstract class W6TrophyItem : ModItem
	{
		protected abstract int TileType { get; }

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(TileType);
			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}
