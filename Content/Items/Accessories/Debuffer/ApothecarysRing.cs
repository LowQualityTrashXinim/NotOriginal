using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>+12% Potency.</summary>
	public class ApothecarysRing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
