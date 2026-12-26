using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: fires 5 homing star bolts at the nearest enemies, dealing 11 damage each.</summary>
	public class ConjurersWand : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Cooldown => 10;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 1, 0.8f, W5Style.Star), 5);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
