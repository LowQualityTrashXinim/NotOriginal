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
	/// <summary>Healing potions heal 15% more.</summary>
	public class SilverSuture : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void ModifyPotion(Player p, ref int heal) => heal = heal * 115 / 100;

		int potion;

		protected override void Update(Player p) {
			// Potion Sickness that just went up means a potion was used.
			if (p.potionDelay > potion + 60) {
				p.ClearBuff(BuffID.Bleeding);
				p.ClearBuff(BuffID.Poisoned);
			}
			potion = p.potionDelay;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SilverBar, 8).AddIngredient(ItemID.Silk, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
