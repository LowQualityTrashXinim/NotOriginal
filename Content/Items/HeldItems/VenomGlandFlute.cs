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
	/// <summary>Use: fires 10 homing spore bolts at the nearest enemies, dealing 36 damage each, inflicting 3 Toxin.</summary>
	public class VenomGlandFlute : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 4, 0.4f, W5Style.Spore, Affliction.Toxin, 3), 10);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Stacks, 4f);
			Kit.Give(p, Stat.Potency, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.VialofVenom, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
