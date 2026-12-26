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
	/// <summary>+4% critical strike chance.</summary>
	public class DiamondRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Crit => 4;

		protected override void Update(Player p) => p.GetCritChance(DamageClass.Generic) += Crit;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Diamond, 6).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Diamond, 6).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
