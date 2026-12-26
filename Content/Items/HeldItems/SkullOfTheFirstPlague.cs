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
	/// <summary>Use: inflicts 8 Toxin on every enemy within 26 tiles and gives you +40% Potency for 8s.</summary>
	public class SkullOfTheFirstPlague : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Cooldown => 13;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 26f, Affliction.Toxin, 8, 5) | Kit.Boost(p, Stat.Potency, 0.4f, 8f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.03f * Math.Min(10, Kit.Afflicted(p, 40f)));
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 18f, 0.8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
