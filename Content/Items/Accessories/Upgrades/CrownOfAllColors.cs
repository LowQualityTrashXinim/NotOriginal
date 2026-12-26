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
	/// <summary>Crown of All Colors, made from the Radiant Crown.</summary>
	public class CrownOfAllColors : RadiantCrown
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 10;

		protected override float Damage => 0.11f;
		protected override int Crit => 10;
		protected override int Vigor => 60;
		protected override int Gems => 7;

		protected override void Update(Player p) {
			base.Update(p);
			p.maxMinions++;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RadiantCrown>().AddIngredient(ItemID.FragmentSolar, 3).AddIngredient(ItemID.FragmentVortex, 3).AddIngredient(ItemID.FragmentNebula, 3).AddIngredient(ItemID.FragmentStardust, 3).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
