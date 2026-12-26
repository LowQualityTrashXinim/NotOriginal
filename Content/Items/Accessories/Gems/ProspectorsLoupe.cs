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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>+15% mining speed.</summary>
	public class ProspectorsLoupe : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int stillFor;

		protected override void Update(Player p) {
			p.pickSpeed -= 0.15f;
			stillFor = Still(p) ? stillFor + 1 : 0;
			if (stillFor > 30) p.findTreasure = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 8).AddIngredient(ItemID.Diamond, 2).AddIngredient(ItemID.Glass, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
