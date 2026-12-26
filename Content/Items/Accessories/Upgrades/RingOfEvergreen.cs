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
	/// <summary>Ring of Evergreen, made from the Ring of the Old Forest.</summary>
	public class RingOfEvergreen : RingOfTheOldForest
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int OneIn => 4;
		protected override int Leaves => 3;
		protected override float Share => 0.7f;

		protected override void Update(Player p) {
			base.Update(p);
			p.lifeRegen += 4;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RingOfTheOldForest>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
