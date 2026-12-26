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
	/// <summary>Use: gives you +25% damage reduction for 5s.</summary>
	public class BeetleKingTotem : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Resist, 0.25f, 5f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
			Kit.Give(p, Stat.Thorns, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
