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
	/// <summary>Hourglass of Eons, made from the Pharaoh's Hourglass: everything it does, stronger, and more.</summary>
	public class HourglassOfEons : PharaohsHourglass
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.25f);
			Kit.Give(p, Stat.Might, 0.15f);
			if (Kit.Idle(p)) Kit.Give(p, Stat.Tempo, 0.2f);
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 8f, () => Kit.Stasis(p, 20f, 3f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsHourglass>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
