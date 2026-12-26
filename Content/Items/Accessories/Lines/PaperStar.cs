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
	/// <summary>Every 2s, fires 1 homing star bolt at the nearest enemies, dealing 9 damage.</summary>
	public class PaperStar : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Volley(p, Kit.Power(p, 1, 0.7f, W5Style.Star), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
