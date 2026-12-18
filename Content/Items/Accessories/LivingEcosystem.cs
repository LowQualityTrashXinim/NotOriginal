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
	public class LivingEcosystem : W6Accessory
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Value => Item.sellPrice(gold: 3);
		protected override void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player) { acc.seedlingPouch = acc.antJar = true; w6.ecosystem = true; }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SeedlingPouch>().AddIngredient<AntColonyJar>().AddIngredient<Thornhide>(6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
