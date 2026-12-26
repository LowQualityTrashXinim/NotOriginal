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
	/// <summary>+20% Reach.</summary>
	public class MagnifyingEye : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.2f);
			Kit.Give(p, Stat.Might, 0.05f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
