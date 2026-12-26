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
	/// <summary>Merchant's Hourglass, made from the Beggar's Hourglass: everything it does, stronger, and more.</summary>
	public class MerchantsHourglass : BeggarsHourglass
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.09f);
			Kit.Give(p, Stat.Might, 0.06f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BeggarsHourglass>().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
