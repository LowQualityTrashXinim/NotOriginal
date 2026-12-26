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
	public class BravadoAle : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Buff => ModContent.BuffType<BravadoAleBuff>();
		protected override int Minutes => 5;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.Mushroom, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+1 defense for each enemy within 25 tiles, up to 8 enemies.</summary>
	public class BravadoAleBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 1f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
			Kit.Give(p, Stat.Thorns, 0.02f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
		}
	}
}
