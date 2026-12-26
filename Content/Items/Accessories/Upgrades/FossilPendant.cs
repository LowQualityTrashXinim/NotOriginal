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
	/// <summary>Fossil Pendant, made from the Resin Pendant.</summary>
	public class FossilPendant : ResinPendant
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 4;

		protected override void Update(Player p) {
			base.Update(p);
			p.buffImmune[BuffID.Slow] = true;
			p.buffImmune[BuffID.Confused] = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ResinPendant>().AddIngredient(ItemID.ThePlan).AddIngredient(ItemID.FossilOre, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
