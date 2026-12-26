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
	/// <summary>+10 max life.</summary>
	public class PenitentsCord : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 10f);
			Kit.Give(p, Stat.Defense, 1f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.02f * Kit.Missing(p));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Coral, 6).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Coral, 6).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
		}
	}
}
