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
	/// <summary>Use: drags non-boss enemies within 28 tiles to you.</summary>
	public class OldSeaAnchor : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Pull(p, 28f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
