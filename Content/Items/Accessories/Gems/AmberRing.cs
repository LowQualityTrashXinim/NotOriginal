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
	/// <summary>Hitting a non-boss enemy has a 1 in 12 chance to trap it in resin for 1s.</summary>
	public class AmberRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!Boss(target) && Main.rand.NextBool(12)) Status(target).root = 60;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amber, 6).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Amber, 6).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
