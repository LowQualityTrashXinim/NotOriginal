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
	/// <summary>Use: fires 12 leaf bolts in every direction, dealing (5 + 120% of your defense) damage each.</summary>
	public class HedgeLantern : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Ring(p, Kit.Thorn(p, 1, 0.8f, W5Style.Leaf), 12);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Thorns, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
		}
	}
}
