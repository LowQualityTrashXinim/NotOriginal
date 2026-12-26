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
	/// <summary>Moon Unending, made from the Lunar Diadem.</summary>
	public class MoonUnending : LunarDiadem
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override bool Night => true;
		protected override float Shard => 0.8f;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LunarDiadem>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
