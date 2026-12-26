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
	/// <summary>Use: fires 8 sticky, exploding leaf bolts at the nearest enemies, dealing 90 damage each, inflicting 2 Toxin.</summary>
	public class SeedCannonHorn : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Volley(p, Kit.Power(p, 4, 1f, W5Style.Leaf, Affliction.Toxin, 2), 8, Flight.Sticky);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.18f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
