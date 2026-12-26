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
	/// <summary>Use: inflicts 5 Toxin on every enemy within 12 tiles.</summary>
	public class WitchsLadle : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 12f, Affliction.Toxin, 5, 1);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
