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
	public class CometStompers : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int Value => Item.sellPrice(gold: 8);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { w5.bouncecap = w5.meteorAnklet = true; w6.cometStompers = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Bouncecap>().AddIngredient<MeteorAnklet>().AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
