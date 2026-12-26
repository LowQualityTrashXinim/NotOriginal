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
	/// <summary>Use: inflicts 4 Bleed on every enemy within 10 tiles.</summary>
	public class BarbersBasin : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 10f, Affliction.Bleed, 4, 1);
		}

		public override void UpdateHeld(Player p) {
			if (Kit.Swarmed(p)) Kit.Give(p, Stat.Potency, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.Bottle).AddTile(TileID.Anvils).Register();
		}
	}
}
