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
	public class VolatileSolvent : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<VolatileSolventBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.SoulofFlight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 7s, detonates all afflictions within 30 tiles, dealing 90% of their remaining damage at once.</summary>
	public class VolatileSolventBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 7f, () => Kit.DetonateAll(p, 30f, 0.9f));
		}
	}
}
