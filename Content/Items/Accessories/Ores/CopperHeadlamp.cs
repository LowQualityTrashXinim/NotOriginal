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
	/// <summary>Lights your way.</summary>
	public class CopperHeadlamp : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected override void Update(Player p) {
			p.pickSpeed -= 0.12f;
			Lighting.AddLight(p.Center + new Vector2(p.direction * 40f, 0f), 0.95f, 0.8f, 0.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.Torch, 15).AddIngredient(ItemID.Glass, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
