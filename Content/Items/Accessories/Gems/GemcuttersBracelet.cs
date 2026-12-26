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
	/// <summary>+2% damage for each other ore, gem or upgrade line accessory you wear.</summary>
	public class GemcuttersBracelet : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void Late(Player p) => p.GetDamage(DamageClass.Generic) += 0.02f * (p.GetModPlayer<GearPlayer>().active.FindAll(g => g is GearAccessory and not StyleAccessory).Count - 1);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SilverBar, 6).AddIngredient(ItemID.Topaz, 2).AddIngredient(ItemID.Emerald, 2).AddIngredient(ItemID.Ruby, 2).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TungstenBar, 6).AddIngredient(ItemID.Topaz, 2).AddIngredient(ItemID.Emerald, 2).AddIngredient(ItemID.Ruby, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
