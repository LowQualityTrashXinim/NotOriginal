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
	/// <summary>Ring of the Old Forest, made from the Wildgem Ring.</summary>
	public class RingOfTheOldForest : WildgemRing
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int OneIn => 5;
		protected override float Share => 0.6f;
		int rest;

		protected override void Update(Player p) {
			if (rest > 0) rest--;
		}

		protected override void Shed(Player p, NPC target, int dmg) {
			base.Shed(p, target, dmg);
			if (rest > 0 || !Real(target)) return;
			rest = 60;
			Heal(p, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WildgemRing>().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ModContent.ItemType<BulbPetal>(), 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
