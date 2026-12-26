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
	/// <summary>Stick of the Endless Storm, made from the Typhoon Stick: everything it does, stronger, and more.</summary>
	public class StickOfTheEndlessStorm : TyphoonStick
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.18f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Skyfall(p, Kit.Power(p, 5, 0.7f, W5Style.Electric, Affliction.Shock, 2), 5));
			Kit.Every(p, this, 1, 5f, () => Kit.Twister(p, Kit.Power(p, 5, 0.5f, W5Style.Water)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TyphoonStick>().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
