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
	/// <summary>Eye of the Deep Sky, made from the Astrologer's Pendant.</summary>
	public class EyeOfTheDeepSky : AstrologersPendant
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int MaxMana => 120;
		protected override int MagicCrit => 10;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) => m.ModifyHurtInfo += (ref Player.HurtInfo info) => {
			int paid = Math.Min(info.Damage / 5, p.statMana / 2);
			if (paid <= 0) return;
			info.Damage -= paid;
			p.statMana -= paid * 2;
		};

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AstrologersPendant>().AddIngredient(ItemID.FragmentNebula, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
