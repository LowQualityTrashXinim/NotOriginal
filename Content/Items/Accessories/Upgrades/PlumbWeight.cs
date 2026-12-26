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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Plumb Weight, made from the Lead Sinker.</summary>
	public class PlumbWeight : LeadSinker
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override float WeighedBonus => 0.08f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LeadSinker>().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.Bone, 20).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
