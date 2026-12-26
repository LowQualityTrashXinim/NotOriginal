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
	/// <summary>Unburning Star, made from the Arclight Filament.</summary>
	public class UnburningStar : ArclightFilament
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override float Cap => 0.22f;
		int nova;

		protected override void Update(Player p) {
			base.Update(p);
			if (!Full || !Warm || ++nova < 240) return;
			nova = 0;
			Burst(p, p.Center, 12f, Pct(Weapon(p), 2f), W5Style.Fire, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArclightFilament>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
