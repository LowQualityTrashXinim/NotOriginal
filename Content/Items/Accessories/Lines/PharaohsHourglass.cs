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
	/// <summary>Pharaoh's Hourglass, made from the Sorcerer's Hourglass: everything it does, stronger, and more.</summary>
	public class PharaohsHourglass : SorcerersHourglass
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.16f);
			Kit.Give(p, Stat.Might, 0.12f);
			if (Kit.Idle(p)) Kit.Give(p, Stat.Tempo, 0.12f);
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SorcerersHourglass>().AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
