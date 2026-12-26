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
	/// <summary>Every 16 tiles you move, drops a fire mine that bursts when an enemy comes near, dealing 39 damage within 6 tiles.</summary>
	public class MinefieldBoots : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		public override void Late(Player p) {
			if (Kit.Walked(p, this, 0, 16f)) Kit.Mine(p, Kit.Power(p, 2, 1.4f, W5Style.Fire), 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.GoldBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.PlatinumBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
