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
	/// <summary>Every 1.8s, fires 1 bouncing brass bolt at the nearest enemies, dealing 12 damage.</summary>
	public class HoppingCoin : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Volley(p, Kit.Power(p, 1, 0.9f, W5Style.Brass), 1, Flight.Ricochet));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
