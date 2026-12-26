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
	/// <summary>Storming Blade Ring, made from the Dancing Blade Ring: everything it does, stronger, and more.</summary>
	public class StormingBladeRing : DancingBladeRing
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.12f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 4, 0.6f, W5Style.Steel, Affliction.Bleed, 1), 4, 8f));
			Kit.Every(p, this, 1, 2f, () => Kit.Volley(p, Kit.Power(p, 4, 0.6f, W5Style.Steel), 2, Flight.Straight));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DancingBladeRing>().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
