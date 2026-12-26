using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Ward Eternal, made from the Ghostplate Ward: everything it does, stronger, and more.</summary>
	public class WardEternal : GhostplateWard
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
			Kit.Give(p, Stat.Barrier, 100f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 12f)) { Kit.Star(p, Kit.Thorn(p, 5, 2f, W5Style.Light), 12, 24f); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GhostplateWard>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
