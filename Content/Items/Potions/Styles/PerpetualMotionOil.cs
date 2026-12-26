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
	public class PerpetualMotionOil : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<PerpetualMotionOilBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.SoulofSight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While moving fast: +10% Tempo.</summary>
	public class PerpetualMotionOilBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Tempo, 0.25f);
			if (Kit.Moving(p)) Kit.Give(p, Stat.Tempo, 0.1f);
		}
	}
}
