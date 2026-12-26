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
	/// <summary>Deepgem Ring, made from the Tidegem Ring.</summary>
	public class DeepgemRing : TidegemRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Restored => 4;
		protected override int MaxMana => 40;

		protected override void Update(Player p) {
			base.Update(p);
			p.magicCuffs = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TidegemRing>().AddIngredient(ItemID.MagicCuffs).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
