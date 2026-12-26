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
	public class DoubleVisionAbsinthe : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<DoubleVisionAbsintheBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.PixieDust, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+1 Amount.</summary>
	public class DoubleVisionAbsintheBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Amount, 1f);
		}
	}
}
