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
	/// <summary>Imperial Crown, made from the Regal Crown.</summary>
	public class ImperialCrown : RegalCrown
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 5;

		protected override float Damage => 0.06f;
		protected override int Crit => 6;
		protected override int Vigor => 35;
		protected override int Gems => 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RegalCrown>().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.CrystalShard, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
