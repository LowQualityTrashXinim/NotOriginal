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
	/// <summary>Every 1.2s, drops 3 star beams from the sky on random enemies, dealing 102 damage each.</summary>
	public class CometShowerBottle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.2f, () => Kit.Skyfall(p, Kit.Power(p, 5, 0.6f, W5Style.Star), 3));
			if (Kit.Walked(p, this, 1, 24f)) Kit.Nova(p, Kit.Power(p, 5, 1.2f, W5Style.Star), 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
