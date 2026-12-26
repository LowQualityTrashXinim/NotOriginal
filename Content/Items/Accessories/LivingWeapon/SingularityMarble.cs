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
	/// <summary>Every 5s, drags non-boss enemies within 35 tiles to you and fires 16 void bolts in every direction, dealing 153 damage each.</summary>
	public class SingularityMarble : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 5f, () => Kit.Pull(p, 35f) | Kit.Ring(p, Kit.Power(p, 5, 0.9f, W5Style.Void), 16));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
