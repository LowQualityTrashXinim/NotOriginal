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
	public class GiantsMeasure : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<GiantsMeasureBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.VialofVenom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+25% Reach.</summary>
	public class GiantsMeasureBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Reach, 0.25f);
			Kit.Give(p, Stat.Might, 0.12f);
		}
	}
}
