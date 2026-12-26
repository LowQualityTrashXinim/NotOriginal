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
	/// <summary>Use: refills your Barrier, heals 20% of your max life and gives you +20% damage and +50% Thorns for 8s.</summary>
	public class StandardOfTheLastLegion : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Cooldown => 18;

		protected override bool Use(Player p) {
			return Kit.Refill(p) | Kit.HealShare(p, 0.2f) | Kit.Boost(p, Stat.Damage, 0.2f, 8f) | Kit.Boost(p, Stat.Thorns, 0.5f, 8f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 3f * Math.Min(8, Kit.Near(p.Center, 25f).Count));
			Kit.Give(p, Stat.Barrier, 100f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
