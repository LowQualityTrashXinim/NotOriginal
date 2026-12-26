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
	/// <summary>Every 3s, inflicts 1 Burn on every enemy within 7 tiles.</summary>
	public class PipeOfEmbers : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Miasma(p, 7f, Affliction.Burn, 1, 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.VileMushroom, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.ViciousMushroom, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
