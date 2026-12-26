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
	/// <summary>Use: detonates all afflictions within 40 tiles, dealing 140% of their remaining damage at once.</summary>
	public class ReactorCoreOrb : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Cooldown => 10;

		protected override bool Use(Player p) {
			return Kit.DetonateAll(p, 40f, 1.4f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
			Kit.Give(p, Stat.Lasting, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
