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
	/// <summary>Sparkgem Ring, made from the Topaz Ring.</summary>
	public class SparkgemRing : TopazRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int OneIn => 7;
		protected override float Share => 0.5f;
		protected virtual float Haste => 0.04f;

		protected override void Update(Player p) => p.GetAttackSpeed(DamageClass.Generic) += Haste;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TopazRing>().AddIngredient(ItemID.MeteoriteBar, 10).AddIngredient(ItemID.Topaz, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
