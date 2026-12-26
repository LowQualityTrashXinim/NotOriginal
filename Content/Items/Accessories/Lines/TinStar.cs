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
	/// <summary>Tin Star, made from the Paper Star: everything it does, stronger, and more.</summary>
	public class TinStar : PaperStar
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.05f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Volley(p, Kit.Power(p, 2, 0.55f, W5Style.Star), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PaperStar>().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
