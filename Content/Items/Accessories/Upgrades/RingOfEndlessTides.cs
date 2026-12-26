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
	/// <summary>Ring of Endless Tides, made from the Ring of the Undertow.</summary>
	public class RingOfEndlessTides : RingOfTheUndertow
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Restored => 7;
		protected override int MaxMana => 60;

		public override void Late(Player p) {
			if (p.statMana < p.statManaMax2 * 0.3f) p.manaCost *= 0.5f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RingOfTheUndertow>().AddIngredient(ItemID.FragmentNebula, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
