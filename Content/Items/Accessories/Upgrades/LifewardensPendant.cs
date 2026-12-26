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
	/// <summary>Lifewarden's Pendant, made from the Hearthgem Pendant.</summary>
	public class LifewardensPendant : HearthgemPendant
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int MaxLife => 45;

		public override void ModifyPotion(Player p, ref int heal) => heal = heal * 115 / 100;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HearthgemPendant>().AddIngredient(ItemID.SoulofLight, 10).AddIngredient(ItemID.PixieDust, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
