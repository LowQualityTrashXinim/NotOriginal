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
	/// <summary>Every 3s, fires 2 rolling brass bolts at the nearest enemies, dealing 9 damage each.</summary>
	public class WindUpMouseKey : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Volley(p, Kit.Power(p, 1, 0.7f, W5Style.Brass), 2, Flight.Saw));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
