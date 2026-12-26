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
	/// <summary>Use: fires 8 piercing steel bolts at the nearest enemies, dealing 41 damage each.</summary>
	public class BladeDancersFan : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 3, 0.8f, W5Style.Steel), 8, Flight.Straight);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 3, 0.7f, W5Style.Steel, Affliction.Bleed, 1), 3, 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
