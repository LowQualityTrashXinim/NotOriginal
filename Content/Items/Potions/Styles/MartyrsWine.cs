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
	public class MartyrsWine : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<MartyrsWineBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.PixieDust, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+1.5 defense for every 10% of life you are missing.</summary>
	public class MartyrsWineBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 1.5f * Kit.Missing(p));
			Kit.Give(p, Stat.Damage, 0.01f * Kit.Missing(p));
		}
	}
}
