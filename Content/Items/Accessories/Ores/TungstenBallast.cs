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
	/// <summary>While standing on the ground: +6 armor penetration.</summary>
	public class TungstenBallast : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected override void Update(Player p) {
			if (p.velocity.Y == 0f) p.GetArmorPenetration(DamageClass.Generic) += 6;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TungstenBar, 8).AddIngredient(ItemID.StoneBlock, 25).AddTile(TileID.Anvils).Register();
		}
	}
}
