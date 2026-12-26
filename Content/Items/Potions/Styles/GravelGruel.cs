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
	public class GravelGruel : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<GravelGruelBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.Cactus, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>While standing still: +8 defense, +1 life regeneration per second.</summary>
	public class GravelGruelBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 8f); Kit.Give(p, Stat.Regen, 1f); }
		}
	}
}
