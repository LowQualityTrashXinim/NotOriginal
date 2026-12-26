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
	public class SparklingCiderOfSparks : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<SparklingCiderOfSparksBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.FallenStar).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 2.4s, sends a lightning beam through up to 3 enemies, dealing 9 damage each.</summary>
	public class SparklingCiderOfSparksBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Chain(p, Kit.Power(p, 1, 0.7f, W5Style.Electric), 3));
		}
	}
}
