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
	/// <summary>Pipe of Brimstone, made from the Pipe of Embers: everything it does, stronger, and more.</summary>
	public class PipeOfBrimstone : PipeOfEmbers
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.7f, () => Kit.Miasma(p, 9f, Affliction.Burn, 2, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PipeOfEmbers>().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<PipeOfEmbers>().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
