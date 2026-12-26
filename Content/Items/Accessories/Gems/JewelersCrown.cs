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
	/// <summary>+3% damage.</summary>
	public class JewelersCrown : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int Silver => 120;
		protected override int Defense => 2;

		protected virtual float Damage => 0.03f;
		protected virtual int Crit => 3;
		protected virtual int Vigor => 20;

		protected override void Update(Player p) {
			p.GetDamage(DamageClass.Generic) += Damage;
			p.GetCritChance(DamageClass.Generic) += Crit;
			p.statLifeMax2 += Vigor;
			p.statManaMax2 += Vigor;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 10).AddIngredient(ItemID.Amethyst).AddIngredient(ItemID.Topaz).AddIngredient(ItemID.Sapphire).AddIngredient(ItemID.Emerald).AddIngredient(ItemID.Ruby).AddIngredient(ItemID.Diamond).AddIngredient(ItemID.Amber).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 10).AddIngredient(ItemID.Amethyst).AddIngredient(ItemID.Topaz).AddIngredient(ItemID.Sapphire).AddIngredient(ItemID.Emerald).AddIngredient(ItemID.Ruby).AddIngredient(ItemID.Diamond).AddIngredient(ItemID.Amber).AddTile(TileID.Anvils).Register();
		}
	}
}
