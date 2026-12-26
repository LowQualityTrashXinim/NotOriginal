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
	/// <summary>Use: inflicts 4 Hex on every enemy within 14 tiles.</summary>
	public class VoodooNeedleDoll : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 14f, Affliction.Hex, 4, 1);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Lasting, 0.25f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.Cobweb, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
