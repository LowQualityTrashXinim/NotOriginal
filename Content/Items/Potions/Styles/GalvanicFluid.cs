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
	public class GalvanicFluid : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<GalvanicFluidBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Daybloom).AddIngredient(ItemID.SoulofMight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 1.5s, inflicts 2 Shock on every enemy within 13 tiles.</summary>
	public class GalvanicFluidBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Miasma(p, 13f, Affliction.Shock, 2, 4));
		}
	}
}
