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
	/// <summary>Use: detonates all afflictions within 60 tiles, dealing 200% of their remaining damage at once.</summary>
	public class BigCrunchHourglass : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.DetonateAll(p, 60f, 2f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Lasting, 0.4f);
			Kit.Give(p, Stat.Stacks, 3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
