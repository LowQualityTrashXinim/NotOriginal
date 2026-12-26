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
	public class CactusBrew : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<CactusBrewBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.Lens).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+25% Thorns.</summary>
	public class CactusBrewBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Thorns, 0.25f);
		}
	}
}
