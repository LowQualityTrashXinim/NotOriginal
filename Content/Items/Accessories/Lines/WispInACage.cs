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
	/// <summary>Every 6s, summons 1 moon spirit that hunts for 4s, dealing 7 damage.</summary>
	public class WispInACage : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 6f, () => Kit.Spirits(p, Kit.Power(p, 1, 0.5f, W5Style.Lunar), 1, 4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Moonglow, 5).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
