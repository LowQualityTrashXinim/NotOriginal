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
	/// <summary>+50% Lasting.</summary>
	public class EntropyHourglass : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.5f);
			Kit.Give(p, Stat.Potency, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
