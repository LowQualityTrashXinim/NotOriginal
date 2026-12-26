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
	/// <summary>Squall Stick, made from the Rain Stick: everything it does, stronger, and more.</summary>
	public class SquallStick : RainStick
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.05f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.7f, () => Kit.Skyfall(p, Kit.Power(p, 2, 0.9f, W5Style.Electric), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RainStick>().AddIngredient(ItemID.Wire, 30).AddIngredient(ItemID.GoldBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<RainStick>().AddIngredient(ItemID.Wire, 30).AddIngredient(ItemID.PlatinumBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
