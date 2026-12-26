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
	/// <summary>While you haven't attacked for 1s: +25% Might.</summary>
	public class LazySwordsmansGlove : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			if (Kit.Idle(p)) Kit.Give(p, Stat.Might, 0.25f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Lash(p, Kit.Power(p, 2, 0.7f, W5Style.Steel), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
