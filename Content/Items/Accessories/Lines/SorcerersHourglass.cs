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
	/// <summary>Sorcerer's Hourglass, made from the Merchant's Hourglass: everything it does, stronger, and more.</summary>
	public class SorcerersHourglass : MerchantsHourglass
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.12f);
			Kit.Give(p, Stat.Might, 0.08f);
			if (Kit.Idle(p)) Kit.Give(p, Stat.Tempo, 0.08f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MerchantsHourglass>().AddIngredient(ItemID.PixieDust, 12).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
