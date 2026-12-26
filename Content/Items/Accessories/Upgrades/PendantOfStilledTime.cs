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

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Pendant of Stilled Time, made from the Eonstone Pendant.</summary>
	public class PendantOfStilledTime : EonstonePendant
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 10;

		int hardened;

		protected override void Update(Player p) {
			base.Update(p);
			if (hardened > 0) {
				hardened--;
				p.endurance += 0.12f;
			}
			// Giving back every 4th tick makes 3 seconds of buff last 4.
			if (Main.GameUpdateCount % 4 != 0) return;
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int type = p.buffType[i];
				if (p.buffTime[i] > 60 && !Main.debuff[type] && !Main.buffNoTimeDisplay[type]) p.buffTime[i]++;
			}
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			hardened = 180;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EonstonePendant>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
