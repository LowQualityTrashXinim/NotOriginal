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
	public class PebbleSoda : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<PebbleSodaBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Mushroom, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1.6s, fires 1 bouncing sand bolt at the nearest enemies, dealing 12 damage.</summary>
	public class PebbleSodaBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.6f, () => Kit.Volley(p, Kit.Power(p, 1, 0.9f, W5Style.Sand), 1, Flight.Ricochet));
		}
	}
}
