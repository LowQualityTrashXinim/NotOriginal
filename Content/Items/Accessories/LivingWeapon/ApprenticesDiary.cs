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
	/// <summary>+10% Might.</summary>
	public class ApprenticesDiary : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.1f);
			Kit.Give(p, Stat.Reach, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.Gel, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
