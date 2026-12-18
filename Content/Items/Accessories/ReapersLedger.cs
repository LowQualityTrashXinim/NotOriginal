using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Accessories
{
	public class ReapersLedger : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Value => Item.sellPrice(gold: 5);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.executionScroll = true; acc.graveLantern = true; w6.reapersLedger = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ExecutionScroll>().AddIngredient<GraveLantern>().AddIngredient(ItemID.SoulofFright, 3).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
