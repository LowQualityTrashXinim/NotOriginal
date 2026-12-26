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
	public class OverflowingHumours : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<OverflowingHumoursBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.SoulofNight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+4 to the maximum stacks of every affliction.</summary>
	public class OverflowingHumoursBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Stacks, 4f);
		}
	}
}
