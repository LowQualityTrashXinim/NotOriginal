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
	/// <summary>Crystal Drone Core, made from the Bronze Drone Core: everything it does, stronger, and more.</summary>
	public class CrystalDroneCore : BronzeDroneCore
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 9f, () => Kit.Turret(p, Kit.Power(p, 3, 0.6f, W5Style.Light), 3, 8f));
			Kit.Every(p, this, 1, 9f, () => Kit.Turret(p, Kit.Power(p, 3, 0.5f, W5Style.Light), 2, 6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BronzeDroneCore>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.MythrilBar, 6).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<BronzeDroneCore>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.OrichalcumBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
