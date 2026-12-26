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
	/// <summary>Use: inflicts 5 Hex on every enemy within 16 tiles.</summary>
	public class GraveBell : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 16f, Affliction.Hex, 5, 2);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 9f, Affliction.Hex, 2, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
