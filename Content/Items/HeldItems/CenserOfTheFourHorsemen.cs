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
	/// <summary>Use: inflicts 4 Bleed, 4 Toxin, 4 Rot and 4 Hex on every enemy within 24 tiles.</summary>
	public class CenserOfTheFourHorsemen : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 24f, Affliction.Bleed, 4, 5) | Kit.Miasma(p, 24f, Affliction.Toxin, 4, 5) | Kit.Miasma(p, 24f, Affliction.Rot, 4, 5) | Kit.Miasma(p, 24f, Affliction.Hex, 4, 5);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
