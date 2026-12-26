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
	/// <summary>Star of the First Night, made from the Hallowed Star: everything it does, stronger, and more.</summary>
	public class StarOfTheFirstNight : HallowedStar
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Volley(p, Kit.Power(p, 5, 0.5f, W5Style.Star), 5));
			Kit.Every(p, this, 1, 3f, () => Kit.Skyfall(p, Kit.Power(p, 5, 0.8f, W5Style.Star), 6));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HallowedStar>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
