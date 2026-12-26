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
	/// <summary>+8% movement speed.</summary>
	public class EmeraldPendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual float Speed => 0.08f;

		protected override void Update(Player p) => p.moveSpeed += Speed;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Emerald, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
