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
	/// <summary>Use: inflicts 3 Rot and 3 Toxin on every enemy within 14 tiles.</summary>
	public class BookOfBoils : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 14f, Affliction.Rot, 3, 2) | Kit.Miasma(p, 14f, Affliction.Toxin, 3, 2);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
