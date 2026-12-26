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
	/// <summary>Cage of the Wild Hunt, made from the Poltergeist Cage: everything it does, stronger, and more.</summary>
	public class CageOfTheWildHunt : PoltergeistCage
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Spirits(p, Kit.Power(p, 5, 0.6f, W5Style.Lunar, Affliction.Hex, 2), 5, 5f));
		}

		public override void OnSlay(Player p, NPC target) {
			if (Kit.Nth(p, this, 1, 4)) Kit.Ring(p, Kit.Power(p, 5, 0.7f, W5Style.Lunar), 10);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PoltergeistCage>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
