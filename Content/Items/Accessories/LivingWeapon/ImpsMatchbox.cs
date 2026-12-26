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
	/// <summary>Every 1.5s, fires 2 homing fire bolts at the nearest enemies, dealing 14 damage each, inflicting 1 Burn.</summary>
	public class ImpsMatchbox : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Volley(p, Kit.Power(p, 2, 0.5f, W5Style.Fire, Affliction.Burn, 1), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
