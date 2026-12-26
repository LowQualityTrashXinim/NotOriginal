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
	/// <summary>Every 3s, inflicts 1 Toxin on every enemy within 7 tiles.</summary>
	public class LeakyVial : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Miasma(p, 7f, Affliction.Toxin, 1, 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
