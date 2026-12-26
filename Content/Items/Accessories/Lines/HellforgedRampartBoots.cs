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
	/// <summary>Hellforged Rampart Boots, made from the Rampart Boots: everything it does, stronger, and more.</summary>
	public class HellforgedRampartBoots : RampartBoots
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 5f); Kit.Give(p, Stat.Thorns, 0.15f); }
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RampartBoots>().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<RampartBoots>().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<RampartBoots>().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<RampartBoots>().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
