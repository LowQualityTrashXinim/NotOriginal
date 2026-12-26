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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>6% reduced mana cost.</summary>
	public class PlatinumTiara : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual float Cheaper => 0.06f;

		protected override void Update(Player p) => p.manaCost -= Cheaper;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
