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
	/// <summary>Bronze Drone Core, made from the Clay Drone Core: everything it does, stronger, and more.</summary>
	public class BronzeDroneCore : ClayDroneCore
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.06f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 10f, () => Kit.Turret(p, Kit.Power(p, 2, 0.6f, W5Style.Brass), 3, 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ClayDroneCore>().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<ClayDroneCore>().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
