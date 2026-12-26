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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>Debuffs on you run out 25% faster.</summary>
	public class AmberPendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		/// <summary>One extra tick off your debuffs every so many ticks.</summary>
		protected virtual int Faster => 4;

		protected override void Update(Player p) => ShortenDebuffs(p, Faster);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amber, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
