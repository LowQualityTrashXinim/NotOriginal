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
	/// <summary>Mosquito Brooch, made from the Amber Brooch.</summary>
	public class MosquitoBrooch : AmberBrooch
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Insects => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AmberBrooch>().AddIngredient(ItemID.BeeWax, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
