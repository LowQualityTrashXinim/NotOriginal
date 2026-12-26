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
	/// <summary>1 steel orb circles you at 5 tiles, dealing 11 damage.</summary>
	public class LooseBladeRing : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 1, 0.8f, W5Style.Steel), 1, 5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
