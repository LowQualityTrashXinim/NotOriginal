using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Orbiting Blade Ring, made from the Loose Blade Ring: everything it does, stronger, and more.</summary>
	public class OrbitingBladeRing : LooseBladeRing
	{
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 2, 0.7f, W5Style.Steel), 2, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LooseBladeRing>().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<LooseBladeRing>().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
