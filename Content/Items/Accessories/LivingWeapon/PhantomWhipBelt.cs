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
	/// <summary>Every 1.8s, slashes 10 tiles to both sides with void, dealing 22 damage.</summary>
	public class PhantomWhipBelt : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Lash(p, Kit.Power(p, 2, 0.8f, W5Style.Void), 10f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
