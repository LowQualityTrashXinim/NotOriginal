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
	/// <summary>Monsoon Stick, made from the Squall Stick: everything it does, stronger, and more.</summary>
	public class MonsoonStick : SquallStick
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Skyfall(p, Kit.Power(p, 3, 1f, W5Style.Electric, Affliction.Shock, 1), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SquallStick>().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
