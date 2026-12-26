using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 0.7s, fires 1 homing brass bolt at the nearest enemies, dealing 28 damage.</summary>
	public class ClockworkHummingbirdFeather : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 0.7f, () => Kit.Volley(p, Kit.Power(p, 3, 0.55f, W5Style.Brass), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
