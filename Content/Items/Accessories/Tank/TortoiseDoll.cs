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
	/// <summary>While standing still, every 8s, heals 12 life over 4s.</summary>
	public class TortoiseDoll : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
			Kit.Give(p, Stat.Life, 10f);
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 8f, () => Kit.Mend(p, 12f, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.StoneBlock, 50).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.StoneBlock, 50).AddTile(TileID.Anvils).Register();
		}
	}
}
