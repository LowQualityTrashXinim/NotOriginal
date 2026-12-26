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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Drover's Whistle, made from the Tin Whistle.</summary>
	public class DroversWhistle : TinWhistle
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Flat => 5;
		protected virtual float SummonBonus => 0.05f;

		protected override void Update(Player p) => p.GetDamage(DamageClass.Summon) += SummonBonus;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TinWhistle>().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
