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
	/// <summary>Use: heals 20% of your max life.</summary>
	public class HoneyCenser : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Cooldown => 20;

		protected override bool Use(Player p) {
			return Kit.HealShare(p, 0.2f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
			Kit.Give(p, Stat.Regen, 3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
