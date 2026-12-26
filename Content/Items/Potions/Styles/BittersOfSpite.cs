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
	public class BittersOfSpite : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<BittersOfSpiteBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.Cobweb, 5).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+15% Potency.</summary>
	public class BittersOfSpiteBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
		}
	}
}
