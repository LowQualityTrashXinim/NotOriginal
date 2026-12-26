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
	/// <summary>Killing an enemy spreads 50% of its afflictions to enemies within 12 tiles.</summary>
	public class CarrionFeather : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 12f, 0.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.JungleSpores, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
