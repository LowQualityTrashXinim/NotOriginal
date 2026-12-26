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
	/// <summary>Lunar Diadem, made from the Nightsilver Choker.</summary>
	public class LunarDiadem : NightsilverChoker
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int NightCrit => 12;
		protected override float Shard => 0.65f;

		protected override void AtNight(Player p) {
			base.AtNight(p);
			p.GetDamage(DamageClass.Generic) += 0.08f;
			p.statDefense += 8;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<NightsilverChoker>().AddIngredient(ItemID.SpectreBar, 10).AddIngredient(ItemID.BlackLens).AddTile(TileID.TinkerersWorkbench).Register();
			CreateRecipe().AddIngredient<NightsilverChoker>().AddIngredient(ItemID.SpectreBar, 10).AddIngredient(ItemID.SoulofSight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
