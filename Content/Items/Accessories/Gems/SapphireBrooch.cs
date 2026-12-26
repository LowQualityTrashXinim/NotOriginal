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
	/// <summary>Every 60 mana you spend releases a wave around you, dealing 80% weapon damage (at least 25) within 10 tiles.</summary>
	public class SapphireBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int spentSoFar;

		public override void OnMana(Player p, Item item, int spent) {
			spentSoFar += spent;
			if (spentSoFar < 60) return;
			spentSoFar = 0;
			Burst(p, p.Center, 10f, Pct(Weapon(p), 0.8f, 25), W5Style.Water, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Sapphire, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
