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
	/// <summary>Butcher's Razor, made from the Barber's Razor: everything it does, stronger, and more.</summary>
	public class ButchersRazor : BarbersRazor
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Crit, 2f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Bleed, 2, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BarbersRazor>().AddIngredient(ItemID.ShadowScale, 6).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<BarbersRazor>().AddIngredient(ItemID.TissueSample, 6).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
