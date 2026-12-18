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
	public class WispInAJar : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Value => Item.sellPrice(gold: 1);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.wispJar = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(8).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
