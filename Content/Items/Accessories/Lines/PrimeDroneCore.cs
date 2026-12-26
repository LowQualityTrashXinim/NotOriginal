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
	/// <summary>Prime Drone Core, made from the Crystal Drone Core: everything it does, stronger, and more.</summary>
	public class PrimeDroneCore : CrystalDroneCore
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.12f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 9f, () => Kit.Turret(p, Kit.Power(p, 4, 0.7f, W5Style.Steel), 3, 8f));
			Kit.Every(p, this, 1, 9f, () => Kit.Turret(p, Kit.Power(p, 4, 0.5f, W5Style.Light), 2, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrystalDroneCore>().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
