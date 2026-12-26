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
	/// <summary>Tidegem Ring, made from the Sapphire Ring.</summary>
	public class TidegemRing : SapphireRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Restored => 3;
		protected virtual int MaxMana => 20;

		protected override void Update(Player p) {
			base.Update(p);
			p.statManaMax2 += MaxMana;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SapphireRing>().AddIngredient(ItemID.WaterCandle).AddIngredient(ItemID.Coral, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
