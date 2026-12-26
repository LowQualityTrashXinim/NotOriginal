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
	public class LeechTincture : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<LeechTinctureBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.CursedFlame).AddTile(TileID.Bottles).Register();
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.Ichor).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 2s, heals 1 life for each afflicted enemy within 26 tiles, up to 6.</summary>
	public class LeechTinctureBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Feed(p, 26f, 6));
		}
	}
}
