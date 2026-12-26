using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Accessories.Gems;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Duskgem Ring, made from the Amethyst Ring.</summary>
	public class DuskgemRing : AmethystRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Bolts => 2;
		protected override float Share => 0.5f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AmethystRing>().AddRecipeGroup("NotOriginal:EvilBar", 8).AddIngredient(ItemID.Amethyst, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
