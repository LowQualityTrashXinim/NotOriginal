using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 2s, releases a void blast around you, dealing 136 damage within 16 tiles, inflicting 2 Hex.</summary>
	public class ChoirOfTheVoidBell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Nova(p, Kit.Power(p, 5, 0.8f, W5Style.Void, Affliction.Hex, 2), 16f));
			Kit.Every(p, this, 1, 4f, () => Kit.Spirits(p, Kit.Power(p, 5, 0.6f, W5Style.Void), 3, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
