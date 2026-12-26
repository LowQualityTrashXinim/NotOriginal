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
	/// <summary>Every 2.4s, fires 10 petal bolts in every direction, dealing 26 damage each.</summary>
	public class CherryBlossomFan : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Ring(p, Kit.Power(p, 3, 0.5f, W5Style.Petal), 10));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.MythrilBar, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.OrichalcumBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
