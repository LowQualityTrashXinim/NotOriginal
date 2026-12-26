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
	/// <summary>Bloodgem Ring, made from the Ruby Ring.</summary>
	public class BloodgemRing : RubyRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override void Drink(Player p, NPC.HitInfo hit, int life) => base.Drink(p, hit, life + (hit.Crit ? 1 : 0));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RubyRing>().AddRecipeGroup("NotOriginal:EvilBar", 8).AddRecipeGroup("NotOriginal:EvilChunk", 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
