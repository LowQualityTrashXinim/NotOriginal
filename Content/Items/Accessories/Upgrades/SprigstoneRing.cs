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
	/// <summary>Sprigstone Ring, made from the Emerald Ring.</summary>
	public class SprigstoneRing : EmeraldRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int OneIn => 6;
		protected override float Share => 0.6f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmeraldRing>().AddIngredient(ItemID.JungleSpores, 10).AddIngredient(ItemID.Vine, 3).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
