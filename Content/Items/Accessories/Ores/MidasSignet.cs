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
	/// <summary>+1% damage for each gold coin you carry, up to +6%.</summary>
	public class MidasSignet : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Cap => 6;
		/// <summary>Gold coins needed for each 1%.</summary>
		protected virtual int CoinsPerPercent => 1;

		protected override void Update(Player p) {
			long copper = 0;
			for (int i = 0; i < 58; i++) {
				Item c = p.inventory[i];
				if (c.IsACoin) copper += (long)c.stack * (c.type switch { ItemID.CopperCoin => 1, ItemID.SilverCoin => 100, ItemID.GoldCoin => 10000, _ => 1000000 });
			}
			p.GetDamage(DamageClass.Generic) += 0.01f * Math.Min(Cap, copper / 10000 / CoinsPerPercent);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
