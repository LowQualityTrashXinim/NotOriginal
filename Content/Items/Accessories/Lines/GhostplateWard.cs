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
	/// <summary>Ghostplate Ward, made from the Paladin Ward: everything it does, stronger, and more.</summary>
	public class GhostplateWard : PaladinWard
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 7f);
			Kit.Give(p, Stat.Barrier, 50f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 16f)) { Kit.Nova(p, Kit.Thorn(p, 4, 1.6f, W5Style.Light), 11f); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PaladinWard>().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
