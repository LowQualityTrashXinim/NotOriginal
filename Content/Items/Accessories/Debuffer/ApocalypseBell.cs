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
	/// <summary>Every 5s, detonates all afflictions within 50 tiles, dealing 130% of their remaining damage at once.</summary>
	public class ApocalypseBell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.DetonateAll(p, 50f, 1.3f));
			Kit.Every(p, this, 1, 1.5f, () => Kit.Miasma(p, 16f, Affliction.Burn, 2, 5));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
