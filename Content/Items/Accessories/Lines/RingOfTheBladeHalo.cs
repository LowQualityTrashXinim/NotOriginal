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
	/// <summary>Ring of the Blade Halo, made from the Storming Blade Ring: everything it does, stronger, and more.</summary>
	public class RingOfTheBladeHalo : StormingBladeRing
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 5, 0.6f, W5Style.Steel, Affliction.Bleed, 2), 6, 9f));
			Kit.Every(p, this, 1, 1.4f, () => Kit.Volley(p, Kit.Power(p, 5, 0.6f, W5Style.Steel), 4, Flight.Straight));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormingBladeRing>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
