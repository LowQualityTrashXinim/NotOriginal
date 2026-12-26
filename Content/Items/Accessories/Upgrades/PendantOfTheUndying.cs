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
	/// <summary>Pendant of the Undying, made from the Phoenixgem Pendant.</summary>
	public class PendantOfTheUndying : PhoenixgemPendant
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int MaxLife => 85;
		protected override int Regen => 3;

		public override bool PreKill(Player p) {
			if (p.HasBuff<UndyingCooldown>()) return true;
			p.AddBuff(ModContent.BuffType<UndyingCooldown>(), 18000);
			p.statLife = Math.Max(1, p.statLifeMax2 * 3 / 10);
			p.HealEffect(p.statLife);
			p.SetImmuneTimeForAllTypes(120);
			SoundEngine.PlaySound(SoundID.Item29, p.Center);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PhoenixgemPendant>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
