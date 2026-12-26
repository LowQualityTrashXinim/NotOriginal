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
	/// <summary>Dancing Blade Ring, made from the Orbiting Blade Ring: everything it does, stronger, and more.</summary>
	public class DancingBladeRing : OrbitingBladeRing
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 3, 0.6f, W5Style.Steel, Affliction.Bleed, 1), 3, 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OrbitingBladeRing>().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<OrbitingBladeRing>().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
