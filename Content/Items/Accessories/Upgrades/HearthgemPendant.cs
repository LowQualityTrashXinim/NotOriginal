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
	/// <summary>Hearthgem Pendant, made from the Ruby Pendant.</summary>
	public class HearthgemPendant : RubyPendant
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int MaxLife => 30;
		protected virtual int Regen => 1;

		protected override void Update(Player p) {
			base.Update(p);
			p.lifeRegen += Regen * 2;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RubyPendant>().AddIngredient(ItemID.BandofRegeneration).AddIngredient(ItemID.HellstoneBar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
