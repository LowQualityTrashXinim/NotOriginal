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
	/// <summary>At night: +6% critical strike chance.</summary>
	public class MoonsilverEarring : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int NightCrit => 6;
		protected virtual bool Night => !Main.dayTime;

		protected override void Update(Player p) {
			if (Night) AtNight(p);
		}

		protected virtual void AtNight(Player p) => p.GetCritChance(DamageClass.Generic) += NightCrit;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SilverBar, 8).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
