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
	public class LunarEmbalmingFluid : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<LunarEmbalmingFluidBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.FragmentStardust).AddIngredient(ItemID.Shiverthorn).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+25% Potency.</summary>
	public class LunarEmbalmingFluidBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Potency, 0.25f);
			Kit.Give(p, Stat.Lasting, 0.25f);
		}
	}
}
