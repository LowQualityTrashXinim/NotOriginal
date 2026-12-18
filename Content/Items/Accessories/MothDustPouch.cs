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
	public class MothDustPouch : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Cyan;
		protected override int Value => Item.sellPrice(gold: 10);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w6.mothDust = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
