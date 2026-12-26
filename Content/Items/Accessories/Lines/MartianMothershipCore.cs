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
	/// <summary>Martian Mothership Core, made from the Prime Drone Core: everything it does, stronger, and more.</summary>
	public class MartianMothershipCore : PrimeDroneCore
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.18f);
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 8f, () => Kit.Turret(p, Kit.Power(p, 5, 0.8f, W5Style.Electric), 3, 8f));
			Kit.Every(p, this, 1, 9f, () => Kit.Turret(p, Kit.Power(p, 5, 0.5f, W5Style.Light), 2, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrimeDroneCore>().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
