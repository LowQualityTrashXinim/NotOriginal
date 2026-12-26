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
	/// <summary>Phoenixgem Pendant, made from the Lifewarden's Pendant.</summary>
	public class PhoenixgemPendant : LifewardensPendant
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int MaxLife => 60;
		protected override int Regen => 2;

		protected override void Update(Player p) {
			base.Update(p);
			p.pStone = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LifewardensPendant>().AddIngredient(ItemID.PhilosophersStone).AddIngredient(ItemID.LifeFruit, 2).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
