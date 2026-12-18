using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories
{
	public class PollenSachet : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Value => Item.sellPrice(gold: 6);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.pollenSachet = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(8).AddIngredient(ItemID.Silk, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
