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
	/// <summary>Hallowed Star, made from the Pixie Star: everything it does, stronger, and more.</summary>
	public class HallowedStar : PixieStar
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.3f, () => Kit.Volley(p, Kit.Power(p, 4, 0.6f, W5Style.Star), 3));
			Kit.Every(p, this, 1, 3f, () => Kit.Skyfall(p, Kit.Power(p, 4, 0.8f, W5Style.Star), 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PixieStar>().AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
