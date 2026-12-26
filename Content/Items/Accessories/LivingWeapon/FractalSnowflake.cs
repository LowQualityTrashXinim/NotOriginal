using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 2s, fires 1 splitting ice bolt at the nearest enemies, dealing 36 damage, inflicting 1 Frost.</summary>
	public class FractalSnowflake : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Volley(p, Kit.Power(p, 3, 0.7f, W5Style.Ice, Affliction.Frost, 1), 1, Flight.Fractal));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
