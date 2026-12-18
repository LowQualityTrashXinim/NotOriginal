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
	public class GrandLedger : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Value => Item.sellPrice(gold: 15);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { acc.echoLedger = acc.marginalia = true; w5.abacus = true; w6.grandLedger = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoLedger>().AddIngredient<MarginaliaBookmark>().AddIngredient<CelestialAbacus>().AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
