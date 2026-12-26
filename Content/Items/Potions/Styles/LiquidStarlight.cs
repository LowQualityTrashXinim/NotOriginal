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
	public class LiquidStarlight : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<LiquidStarlightBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.FragmentVortex).AddIngredient(ItemID.Moonglow).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1s, drops 2 star beams from the sky on random enemies, dealing 118 damage each.</summary>
	public class LiquidStarlightBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Skyfall(p, Kit.Power(p, 5, 0.7f, W5Style.Star), 2));
		}
	}
}
