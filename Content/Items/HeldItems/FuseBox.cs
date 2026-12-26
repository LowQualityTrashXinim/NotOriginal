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
	/// <summary>Use: detonates all afflictions within 30 tiles, dealing 100% of their remaining damage at once.</summary>
	public class FuseBox : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Cooldown => 10;

		protected override bool Use(Player p) {
			return Kit.DetonateAll(p, 30f, 1f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Lasting, 0.2f);
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
