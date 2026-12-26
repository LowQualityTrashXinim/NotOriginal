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
	/// <summary>While underground.</summary>
	public class MinersKeystone : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected override void Update(Player p) {
			if (!p.ZoneDirtLayerHeight && !p.ZoneRockLayerHeight && !p.ZoneUnderworldHeight) return;
			p.statDefense += 5;
			p.GetDamage(DamageClass.Generic) += 0.06f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.StoneBlock, 50).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Amber, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
