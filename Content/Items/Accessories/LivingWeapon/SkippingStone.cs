using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 14 tiles you move, fires 2 bouncing water bolts at the nearest enemies, dealing 9 damage each.</summary>
	public class SkippingStone : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 14f)) Kit.Volley(p, Kit.Power(p, 1, 0.7f, W5Style.Water), 2, Flight.Ricochet);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Coral, 6).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
