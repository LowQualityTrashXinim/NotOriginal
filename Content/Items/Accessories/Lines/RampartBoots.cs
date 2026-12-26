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
	/// <summary>While standing still: +3 defense, +10% Thorns.</summary>
	public class RampartBoots : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 3f); Kit.Give(p, Stat.Thorns, 0.1f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Shackle).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Shackle).AddTile(TileID.Anvils).Register();
		}
	}
}
