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

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Ring of the First Storm, made from the Stormgem Ring.</summary>
	public class RingOfTheFirstStorm : StormgemRing
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int OneIn => 5;
		protected override float Share => 0.8f;
		protected override float Size => 8f;
		protected override float Haste => 0.1f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormgemRing>().AddIngredient(ItemID.FragmentVortex, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
