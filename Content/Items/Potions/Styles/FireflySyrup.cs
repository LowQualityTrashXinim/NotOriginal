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
	public class FireflySyrup : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<FireflySyrupBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.Lens).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+12% Might.</summary>
	public class FireflySyrupBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Might, 0.12f);
		}
	}
}
