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
	/// <summary>Use: fires 8 homing light bolts at the nearest enemies, dealing 14 damage each.</summary>
	public class TomeOfPaperCranes : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Cooldown => 10;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 2, 0.5f, W5Style.Light), 8);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1f, () => Kit.Volley(p, Kit.Power(p, 2, 0.6f, W5Style.Light), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 12).AddIngredient(ItemID.Feather, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
