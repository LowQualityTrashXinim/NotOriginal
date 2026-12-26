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
	/// <summary>+30 maximum mana.</summary>
	public class SapphirePendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int MaxMana => 30;

		protected override void Update(Player p) => p.statManaMax2 += MaxMana;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Sapphire, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
