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
	/// <summary>Every 1.4s, fires 3 lobbed leaf bolts at the nearest enemies, dealing 45 damage each, inflicting 1 Toxin.</summary>
	public class PlanterasCradleSeed : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Volley(p, Kit.Power(p, 4, 0.5f, W5Style.Leaf, Affliction.Toxin, 1), 3, Flight.Lob));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
