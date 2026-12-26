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
	/// <summary>Pixie Star, made from the Tin Star: everything it does, stronger, and more.</summary>
	public class PixieStar : TinStar
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Volley(p, Kit.Power(p, 3, 0.5f, W5Style.Star), 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TinStar>().AddIngredient(ItemID.PixieDust, 12).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
