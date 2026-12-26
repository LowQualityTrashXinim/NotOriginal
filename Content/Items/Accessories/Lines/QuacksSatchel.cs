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
	/// <summary>+6% Potency.</summary>
	public class QuacksSatchel : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.06f);
			Kit.Give(p, Stat.Lasting, 0.06f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
