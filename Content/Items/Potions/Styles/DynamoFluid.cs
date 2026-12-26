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
	public class DynamoFluid : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<DynamoFluidBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.SoulofFright).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While moving fast: +15% Might, +15% Tempo.</summary>
	public class DynamoFluidBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			if (Kit.Moving(p)) { Kit.Give(p, Stat.Might, 0.15f); Kit.Give(p, Stat.Tempo, 0.15f); }
		}
	}
}
