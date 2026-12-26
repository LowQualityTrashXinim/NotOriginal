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
	/// <summary>Every 1.8s, sends a lightning beam through up to 5 enemies, dealing 31 damage each.</summary>
	public class StormJar : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Chain(p, Kit.Power(p, 3, 0.6f, W5Style.Electric), 5));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.MythrilBar, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.OrichalcumBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
