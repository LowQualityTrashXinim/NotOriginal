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
	/// <summary>+10% Potency.</summary>
	public class PlagueDoctorsMask : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.1f);
			Kit.Give(p, Stat.Stacks, 2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.VilePowder, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.ViciousPowder, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
