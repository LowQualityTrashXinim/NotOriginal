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
	/// <summary>Nightmare Ring, made from the Voidgem Ring.</summary>
	public class NightmareRing : VoidgemRing
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Every => 4;
		protected override int Bolts => 3;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<VoidgemRing>().AddIngredient(ItemID.SoulofFright, 10).AddIngredient(ItemID.Ectoplasm, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
