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
	/// <summary>Use: gives you +10 defense for 6s.</summary>
	public class StoneTotem : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Defense, 10f, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.AntlionMandible, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
