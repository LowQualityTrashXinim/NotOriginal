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
	/// <summary>Use: gives you +15% damage reduction and +15% damage for 6s.</summary>
	public class CavalierStandard : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Cooldown => 15;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Resist, 0.15f, 6f) | Kit.Boost(p, Stat.Damage, 0.15f, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
