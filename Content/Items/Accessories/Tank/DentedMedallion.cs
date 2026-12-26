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
	/// <summary>+1 defense.</summary>
	public class DentedMedallion : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f);
			Kit.Give(p, Stat.Defense, 1f * Math.Min(6, Kit.Near(p.Center, 25f).Count));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
		}
	}
}
