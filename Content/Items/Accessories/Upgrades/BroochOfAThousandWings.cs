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
	/// <summary>Brooch of a Thousand Wings, made from the Queen's Brooch.</summary>
	public class BroochOfAThousandWings : QueensBrooch
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Wait => 120;
		protected override int Insects => 5;
		protected override float Share => 0.7f;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetDamage(DamageClass.Summon) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<QueensBrooch>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
