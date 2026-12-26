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
	/// <summary>Every 5th kill drops 8 star beams from the sky on random enemies, dealing 170 damage each.</summary>
	public class ConquerorsConstellationCrown : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.2f);
		}

		public override void OnSlay(Player p, NPC target) {
			if (Kit.Nth(p, this, 0, 5)) Kit.Skyfall(p, Kit.Power(p, 5, 1f, W5Style.Star), 8);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
