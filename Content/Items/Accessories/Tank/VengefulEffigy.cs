using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>+15% Thorns.</summary>
	public class VengefulEffigy : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Thorns, 0.15f);
			Kit.Give(p, Stat.Thorns, 0.05f * Kit.Missing(p));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
