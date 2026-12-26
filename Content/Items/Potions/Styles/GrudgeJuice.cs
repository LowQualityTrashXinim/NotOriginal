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
	public class GrudgeJuice : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<GrudgeJuiceBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.SpiderFang).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+40% Thorns.</summary>
	public class GrudgeJuiceBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Thorns, 0.4f);
			Kit.Give(p, Stat.Defense, 3f);
		}
	}
}
