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
	/// <summary>Patina Coil, made from the Verdigris Band.</summary>
	public class PatinaCoil : VerdigrisBand
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int OneIn => 4;
		protected override float SickBonus => 0.06f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<VerdigrisBand>().AddIngredient(ItemID.JungleSpores, 8).AddIngredient(ItemID.Stinger, 6).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
