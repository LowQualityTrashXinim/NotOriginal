using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>+25% Lasting.</summary>
	public class StoppedPocketWatch : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.25f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
