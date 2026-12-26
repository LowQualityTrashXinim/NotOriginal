using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class LoafersLager : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<LoafersLagerBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.Hellstone).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While you haven't attacked for 1s: +30% Might.</summary>
	public class LoafersLagerBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			if (Kit.Idle(p)) Kit.Give(p, Stat.Might, 0.3f);
		}
	}
}
