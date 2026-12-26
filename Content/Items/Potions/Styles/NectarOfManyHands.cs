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
	public class NectarOfManyHands : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<NectarOfManyHandsBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.FragmentNebula).AddIngredient(ItemID.Daybloom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+2 Amount.</summary>
	public class NectarOfManyHandsBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Amount, 2f);
			Kit.Give(p, Stat.Reach, 0.1f);
		}
	}
}
